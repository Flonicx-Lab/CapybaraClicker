using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

// PlayerPrefs에 계정을 저장하고 비밀번호는 해시로 비교해 인증한다.
public class LocalAuthService : IAuthService
{
    private const string KeyPrefix = "Account_";

    public string LoggedInEmail { get; private set; }

    // 로컬 저장은 기다릴 일이 없어서 async 없이 이미 끝난 결과를 바로 돌려준다.
    public UniTask<AuthResult> LogIn(Account account, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        string key = KeyPrefix + account.Email;
        if (!PlayerPrefs.HasKey(key))
        {
            return UniTask.FromResult(new AuthResult(false, AuthFailReason.AccountNotFound));
        }

        if (PlayerPrefs.GetString(key) != CalculateHash(account.Password))
        {
            return UniTask.FromResult(new AuthResult(false, AuthFailReason.WrongPassword));
        }

        LoggedInEmail = account.Email;
        return UniTask.FromResult(new AuthResult(true, null));
    }

    public UniTask<AuthResult> Register(Account account, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        string key = KeyPrefix + account.Email;
        if (PlayerPrefs.HasKey(key))
        {
            return UniTask.FromResult(new AuthResult(false, AuthFailReason.EmailAlreadyExists));
        }

        PlayerPrefs.SetString(key, CalculateHash(account.Password));

        // 가입은 드물게 일어나므로 즉시 디스크에 써서 강제 종료에도 계정이 남게 한다.
        PlayerPrefs.Save();
        return UniTask.FromResult(new AuthResult(true, null));
    }

    public void LogOut()
    {
        LoggedInEmail = null;
    }

    private static string CalculateHash(string password)
    {
        using var sha256 = SHA256.Create();
        byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return BitConverter.ToString(hash).Replace("-", string.Empty);
    }
}
