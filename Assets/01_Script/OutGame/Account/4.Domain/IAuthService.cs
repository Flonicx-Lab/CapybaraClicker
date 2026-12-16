//가입,로그인,회원가입을 맡는 인증 서비스 약속

using Cysharp.Threading.Tasks;
using System.Threading;

public interface IAuthService
{
    // 로그인
    UniTask<AuthResult> LogIn(Account account, CancellationToken cancellationToken = default);

    // 회원가입
    UniTask<AuthResult> Register(Account account, CancellationToken cancellationToken = default);

    // 로그아웃
    void LogOut();
}
