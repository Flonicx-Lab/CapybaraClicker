using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 로그인 화면의 입력 칸, 안내 글, 로그인 버튼을 다룬다.
public class UI_Login : MonoBehaviour
{
    [SerializeField] private TMP_InputField _emailInputField;
    [SerializeField] private TMP_InputField _passwordInputField;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    private void Start()
    {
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
        // 로그인 동작은 아직 정해지지 않아 비워 둔다.
    }
}
