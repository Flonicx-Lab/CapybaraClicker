// 비밀번호가 길이와 문자 구성 규칙을 지키는지 보는 명세. 영문과 숫자는 ASCII 문자만 센다.
public sealed class PasswordSpecification : ISpecification<string>
{
    public string ErrorMessage =>
        $"비밀번호는 {Account.MinPasswordLength}~{Account.MaxPasswordLength}자이고 영문과 숫자가 하나 이상씩 있어야 합니다.";

    public bool IsSatisfiedBy(string candidate)
    {
        // 비어 있으면 틀린 값이다.
        if (string.IsNullOrEmpty(candidate))
        {
            return false;
        }

        // 길이가 범위를 벗어나면 틀린 값이다.
        if (candidate.Length < Account.MinPasswordLength || candidate.Length > Account.MaxPasswordLength)
        {
            return false;
        }

        // 영문과 숫자가 하나 이상씩 있는지 센다.
        bool hasLetter = false;
        bool hasDigit = false;
        foreach (char c in candidate)
        {
            if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'))
            {
                hasLetter = true;
            }
            else if (c >= '0' && c <= '9')
            {
                hasDigit = true;
            }
        }

        return hasLetter && hasDigit;
    }
}
