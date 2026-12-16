using System;

// 가입과 로그인 요청 본문이다. JsonUtility가 서버 JSON 키와 같은 이름의 공개 필드로 만든다.
[Serializable]
public class AccountRequest
{
    public string email;
    public string password;

    public AccountRequest(string email, string password)
    {
        this.email = email;
        this.password = password;
    }
}
