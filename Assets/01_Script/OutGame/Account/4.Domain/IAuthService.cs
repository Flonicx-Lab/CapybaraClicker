//가입,로그인,회원가입을 맡는 인증 서비스 약속

public interface IAuthService
{
    // 로그인
    void LogIn(Account account);

    // 회원가입
    void Register(Account account);

    // 로그아웃
    void Logout();
}