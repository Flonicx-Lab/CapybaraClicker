using System.Collections;
using TMPro;
using UnityEngine;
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

    [Header("로딩")]
    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;

    private LogInOrRegisterUseCase _logInOrRegisterUseCase;
    private bool _isLoading;

    private void Start()
    {
        _logInOrRegisterUseCase = new LogInOrRegisterUseCase();
        _emailInputField.onValueChanged.AddListener(OnInputValueChanged);
        _passwordInputField.onValueChanged.AddListener(OnInputValueChanged);
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
        RefreshInputState();
    }

    private void OnDestroy()
    {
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

    private void OnInputValueChanged(string inputText)
    {
        RefreshInputState();
    }

    private async void OnLoginButtonClicked()
    {
        if (_isLoading)
        {
            return;
        }

        // 응답을 기다리는 동안 버튼이 다시 눌려 요청이 겹치지 않게 먼저 막는다.
        _isLoading = true;
        AuthResult result = await _logInOrRegisterUseCase.Execute(_emailInputField.text, _passwordInputField.text);
        if (!result.IsSuccess)
        {
            _messageText.text = GetFailMessage(result.FailReason);
            _isLoading = false;
            return;
        }

        _messageText.text = string.Empty;
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);
        StartCoroutine(LoadGameSceneRoutine());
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
        _loginButton.interactable = _logInOrRegisterUseCase.CanExecute(email, password);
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
