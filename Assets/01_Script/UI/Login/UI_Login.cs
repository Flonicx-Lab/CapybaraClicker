using System;
using System.Collections;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 로그인 화면의 입력 칸, 안내 글, 로그인 버튼을 다루고 로그인에 성공하면 로딩 화면을 보이며 게임 씬을 연다.
public class UI_Login : MonoBehaviour
{
    private const string WrongPasswordMessage = "비밀번호가 맞지 않습니다.";
    private const string FailMessage = "로그인에 실패했습니다.";
    private const string GameSceneName = "GameScene";

    // 씬 활성화 전까지 비동기 불러오기의 진행률은 0.9에서 멈춘다.
    private const float SceneLoadProgressMax = 0.9f;

    [SerializeField] private TMP_InputField _emailInputField;
    [SerializeField] private TMP_InputField _passwordInputField;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;
    [SerializeField] private TextMeshProUGUI _loginButtonLabel;
    [SerializeField] private Button _modeLink;

    [Header("로딩")]
    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;
    private bool _isLoading;

    private LogInOrRegisterUseCase _logInOrRegisterUseCase;
    private Selectable[] _tabTargets;
    private readonly LoadLoginPlayerUseCase _loadPlayer = new();
    private CancellationTokenSource _loadCancellation;
    private string _loginButtonText;
    private bool _hasLoadFailure;
    private bool _isRetryDelayed;
    private int _lastLoginFrame = -1;

    private void Start()
    {
        _logInOrRegisterUseCase = new LogInOrRegisterUseCase();
        _loginButtonText = _loginButtonLabel.text;
        PlayerDataManager.Instance.OnLoadRetry += OnLoadRetry;
        _tabTargets = new Selectable[] { _emailInputField, _passwordInputField, _loginButton };
        _emailInputField.onValueChanged.AddListener(OnInputValueChanged);
        _passwordInputField.onValueChanged.AddListener(OnInputValueChanged);
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
        RefreshInputState();
    }

    private void LateUpdate()
    {
        if (_isLoading || !_loginPanel.activeInHierarchy)
        {
            return;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || EventSystem.current == null)
        {
            return;
        }

        if (keyboard.tabKey.wasPressedThisFrame)
        {
            MoveFocus(keyboard.shiftKey.isPressed);
        }

        bool isSubmitPressed = keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame;
        GameObject selected = EventSystem.current.currentSelectedGameObject;
        bool canSubmit = selected == null || selected == _emailInputField.gameObject ||
            selected == _passwordInputField.gameObject || selected == _loginButton.gameObject;
        if (isSubmitPressed && canSubmit && _lastLoginFrame != Time.frameCount &&
            _loginButton.IsActive() && _loginButton.IsInteractable())
        {
            _loginButton.onClick.Invoke();
        }
    }

    private void OnDestroy()
    {
        _loadCancellation?.Cancel();
        if (PlayerDataManager.Instance != null)
        {
            PlayerDataManager.Instance.OnLoadRetry -= OnLoadRetry;
        }

        if (_emailInputField != null)
        {
            _emailInputField.onValueChanged.RemoveListener(OnInputValueChanged);
        }

        if (_passwordInputField != null)
        {
            _passwordInputField.onValueChanged.RemoveListener(OnInputValueChanged);
        }

        if (_loginButton != null)
        {
            _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        }
    }

    private void MoveFocus(bool isReverse)
    {
        GameObject selected = EventSystem.current.currentSelectedGameObject;
        int index = Array.FindIndex(_tabTargets, target => target.gameObject == selected);
        int direction = isReverse ? -1 : 1;
        if (index < 0)
        {
            index = isReverse ? 0 : _tabTargets.Length - 1;
        }

        for (int i = 0; i < _tabTargets.Length; i++)
        {
            index = (index + direction + _tabTargets.Length) % _tabTargets.Length;
            Selectable target = _tabTargets[index];
            if (!target.IsActive() || !target.IsInteractable())
            {
                continue;
            }

            target.Select();
            var inputField = target as TMP_InputField;
            if (inputField != null)
            {
                inputField.ActivateInputField();
            }

            return;
        }
    }

    private void OnInputValueChanged(string inputText)
    {
        _hasLoadFailure = false;
        RefreshInputState();
    }

    private async void OnLoginButtonClicked()
    {
        if (_isLoading)
        {
            _loadCancellation.Cancel();
            PlayerDataManager.Instance.CancelLoad();
            return;
        }

        // 기본 Submit과 Enter 직접 처리가 같은 프레임에 로그인을 두 번 시작하지 않게 한다.
        _lastLoginFrame = Time.frameCount;
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
        _loadCancellation = cancellation;
        _isLoading = true;
        SetLoginControls();
        _messageText.text = "로그인과 데이터를 불러오고 있습니다. 취소할 수 있습니다.";
        try
        {
            AuthResult result = await _loadPlayer.ExecuteAsync(_emailInputField.text, _passwordInputField.text, cancellation.Token);
            if (!result.IsSuccess)
            {
                _messageText.text = GetFailMessage(result.FailReason);
                return;
            }

            _loginPanel.SetActive(false);
            _loadingPanel.SetActive(true);
            StartCoroutine(LoadGameSceneRoutine());
        }
        catch (OperationCanceledException)
        {
            if (this != null)
            {
                _messageText.text = "불러오기를 취소했습니다.";
            }
        }
        catch (ServerRequestException exception)
        {
            HandleServerFailure(exception);
        }
        catch (Exception exception)
        {
            _hasLoadFailure = true;
            _messageText.text = "데이터 형식이나 앱 버전을 확인해야 합니다. 입력은 유지됩니다.";
            Debug.LogWarning("데이터 형식과 앱 버전을 확인하세요. " + exception.Message, this);
        }
        finally
        {
            if (this != null)
            {
                _isLoading = false;
                _loadCancellation = null;
                SetLoginControls();
            }
        }
    }

    private void SetLoginControls()
    {
        _emailInputField.interactable = !_isLoading;
        _passwordInputField.interactable = !_isLoading;
        _modeLink.interactable = !_isLoading;
        _loginButton.interactable = !_isRetryDelayed && (_isLoading ||
            _logInOrRegisterUseCase.CanExecute(_emailInputField.text, _passwordInputField.text));
        if (_isLoading)
        {
            _loginButtonLabel.text = "취소";
            return;
        }

        _loginButtonLabel.text = _hasLoadFailure ? "재시도" : _loginButtonText;
    }

    private void OnLoadRetry(int retryCount)
    {
        if (_isLoading)
        {
            _messageText.text = "연결을 다시 시도합니다. " + retryCount + "/2, 취소할 수 있습니다.";
        }
    }

    private void HandleServerFailure(ServerRequestException exception)
    {
        _hasLoadFailure = true;
        if (exception.IsAuthenticationFailure || exception.StatusCode == 409)
        {
            AccountManager.Instance.LogOut();
            _hasLoadFailure = false;
            _messageText.text = "인증이 만료되었습니다. 다시 로그인해 주세요.";
            return;
        }

        _messageText.text = "연결하지 못했습니다. 입력은 유지되며 다시 시도할 수 있습니다.";
        if (exception.RetryDelay > TimeSpan.Zero)
        {
            _isRetryDelayed = true;
            _messageText.text = "서버가 대기 시간을 지정했습니다. 잠시 후 재시도할 수 있습니다.";
            StartCoroutine(WaitForRetryRoutine((float)exception.RetryDelay.TotalSeconds));
        }
    }

    private IEnumerator WaitForRetryRoutine(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        _isRetryDelayed = false;
        SetLoginControls();
    }

    private IEnumerator LoadGameSceneRoutine()
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(GameSceneName);
        int shownPercent = -1;

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / SceneLoadProgressMax);
            _progressSlider.value = progress;

            // 글자는 퍼센트가 바뀔 때만 새로 만들어 프레임마다 문자열을 할당하지 않는다.
            int percent = Mathf.RoundToInt(progress * 100f);
            if (percent != shownPercent)
            {
                shownPercent = percent;
                _progressText.text = $"{percent}%";
            }

            yield return null;
        }
    }

    private void RefreshInputState()
    {
        string email = _emailInputField.text;
        string password = _passwordInputField.text;

        _messageText.text = GetInputErrorMessage(email, password);
        SetLoginControls();
    }

    // 빈 칸은 아직 입력 전이므로 안내문 없이 버튼만 꺼 둔다.
    private string GetInputErrorMessage(string email, string password)
    {
        string emailError = email.Length > 0 ? _logInOrRegisterUseCase.GetEmailErrorMessage(email) : string.Empty;
        if (emailError.Length > 0)
        {
            return emailError;
        }

        return password.Length > 0 ? _logInOrRegisterUseCase.GetPasswordErrorMessage(password) : string.Empty;
    }

    private static string GetFailMessage(AuthFailReason? failReason)
    {
        return failReason == AuthFailReason.WrongPassword ? WrongPasswordMessage : FailMessage;
    }
}
