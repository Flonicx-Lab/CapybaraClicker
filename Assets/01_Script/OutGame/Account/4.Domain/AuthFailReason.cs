// 가입이나 로그인이 실패한 이유.

public enum AuthFailReason
{
    // 이미 가입된 이메일이다.
    EmailAlreadyExists,

    // 가입되지 않은 계정이다.
    AccountNotFound,

    // 비밀번호가 맞지 않는다.
    WrongPassword,

    // 서버에 닿지 못했거나 서버가 예상 밖의 응답을 돌려줬다.
    ServerError
}