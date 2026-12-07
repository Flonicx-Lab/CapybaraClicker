using System;

// 가입이나 로그인에 쓰는 이메일과 비밀번호를 한 값으로 묶은, 만든 뒤에는 바뀌지 않는 객체.
public sealed class Account
{
    public const int MinPasswordLength = 8;
    public const int MaxPasswordLength = 30;

    private static readonly EmailSpecification s_emailSpecification = new();
    private static readonly PasswordSpecification s_passwordSpecification = new();

    public Account(string email, string password)
    {
        // 이메일이나 비밀번호가 비어 있으면 만들 수 없다.
        if (email == null)
        {
            throw new ArgumentNullException(nameof(email), "이메일이 비어 있습니다.");
        }

        if (password == null)
        {
            throw new ArgumentNullException(nameof(password), "비밀번호가 비어 있습니다.");
        }

        // 규칙은 명세가 판정하고, 어기면 명세의 안내문으로 막는다.
        if (!s_emailSpecification.IsSatisfiedBy(email))
        {
            throw new ArgumentException(s_emailSpecification.ErrorMessage, nameof(email));
        }

        if (!s_passwordSpecification.IsSatisfiedBy(password))
        {
            throw new ArgumentException(s_passwordSpecification.ErrorMessage, nameof(password));
        }

        // 앞뒤 공백을 지우고 소문자로 맞춘다.
        Email = email.Trim().ToLowerInvariant();
        Password = password;
    }

    public string Email { get; }

    public string Password { get; }
}
