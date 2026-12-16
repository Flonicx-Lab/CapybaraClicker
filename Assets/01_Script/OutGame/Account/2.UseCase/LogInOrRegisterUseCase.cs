using Cysharp.Threading.Tasks;
using System.Threading;

// 로그인 버튼 한 번으로, 처음 쓰는 이메일은 가입하고 가입한 이메일은 로그인하는 유스케이스 클래스.
public class LogInOrRegisterUseCase
{
    private readonly EmailSpecification _emailSpecification = new();
    private readonly PasswordSpecification _passwordSpecification = new();

    public bool CanExecute(string email, string password, CancellationToken cancellationToken = default)
    {
        return _emailSpecification.IsSatisfiedBy(email) && _passwordSpecification.IsSatisfiedBy(password);
    }

    // 규칙을 지키면 빈 문자열, 어기면 보여 줄 안내문을 돌려준다.
    public string GetEmailErrorMessage(string email)
    {
        return _emailSpecification.IsSatisfiedBy(email) ? string.Empty : _emailSpecification.ErrorMessage;
    }

    public string GetPasswordErrorMessage(string password)
    {
        return _passwordSpecification.IsSatisfiedBy(password) ? string.Empty : _passwordSpecification.ErrorMessage;
    }

    public async UniTask<AuthResult> Execute(string email, string password, CancellationToken cancellationToken = default)
    {
        // 두 글자로 Account를 만든다(규칙을 어기면 Account가 예외를 던진다).
        var account = new Account(email, password);

        // 먼저 가입을 해 본다. 처음 쓰는 이메일이면 여기서 가입과 로그인이 함께 끝난다.
        AuthResult result = await AccountManager.Instance.Register(account, cancellationToken);

        // 이미 가입된 이메일이면 같은 Account로 로그인한다.
        if (!result.IsSuccess && result.FailReason == AuthFailReason.EmailAlreadyExists)
        {
            result = await AccountManager.Instance.LogIn(account, cancellationToken);
        }

        // 결과를 그대로 돌려준다.
        return result;
    }
}
