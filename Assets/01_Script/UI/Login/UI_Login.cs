using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 로그인 화면의 입력 칸, 안내 글, 로그인 버튼을 다룬다.
public class UI_Login : MonoBehaviour
{
    private const string InvalidInputMessage = "이메일 형식과 비밀번호 규칙을 확인해 주세요.";
    private const string WrongPasswordMessage = "비밀번호가 맞지 않습니다.";
    private const string FailMessage = "로그인에 실패했습니다.";

    [SerializeField] private TMP_InputField _emailInputField;
    [SerializeField] private TMP_InputField _passwordInputField;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    private LogInOrRegisterUseCase _logInOrRegisterUseCase;

    private void Start()
    {
        _logInOrRegisterUseCase = new LogInOrRegisterUseCase();
        _messageText.text = string.Empty;
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
    }

    private void OnDestroy()
    {
        if (_loginButton != null)
        {
            _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        }
    }

    private void OnLoginButtonClicked()
    {
        string email = _emailInputField.text;
        string password = _passwordInputField.text;

        if (!_logInOrRegisterUseCase.CanExecute(email, password))
        {
            _messageText.text = InvalidInputMessage;
            return;
        }

        AuthResult result = _logInOrRegisterUseCase.Execute(email, password);
        _messageText.text = result.IsSuccess ? string.Empty : GetFailMessage(result.FailReason);
    }

    private static string GetFailMessage(AuthFailReason? failReason)
    {
        return failReason == AuthFailReason.WrongPassword ? WrongPasswordMessage : FailMessage;
    }
}