//가입,로그인,회원가입을 맡는 인증 서비스 약속

using Cysharp.Threading.Tasks;

public interface IAuthService
{
    // 로그인
    UniTask<AuthResult> LogIn(Account account);

    // 회원가입
    UniTask<AuthResult> Register(Account account);

    // 로그아웃
    void LogOut();
}