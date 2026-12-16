using System.Collections;
using System.Text.RegularExpressions;
using Cysharp.Threading.Tasks;
using Microsoft.Win32;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// 검증 계정으로 로그인해 게임 화면에 들어가고, 검증 계정이 남긴 저장값을 지운다.
// 사람 검증의 사전 준비와 AI의 Play 확인이 같은 입구를 써서 기능마다 입구와 정리를 다시 만들지 않는다.
public static class VerifyGameEntry
{
    public const string HumanEmail = "verify.human@test.local";
    public const string AiEmail = "verify.ai@test.local";

    // 검증 계정만 이 주소를 쓰므로, 이 글자가 든 저장값은 모두 검증이 만든 것이다.
    private const string VerifyEmailDomain = "@test.local";
    private const string Password = "Verify1234!";
    private const string GameSceneName = "GameScene";
    private const float SceneLoadWaitSeconds = 1f;

    // Windows 에디터는 PlayerPrefs 키를 레지스트리 값 이름으로 저장하며 끝에 해시를 붙인다.
    private static readonly Regex s_hashSuffix = new(@"_h\d+$");

    // 앞선 검증의 상태로 시작하지 않게 그 계정의 저장값을 지우고 들어간다.
    public static IEnumerator EnterFresh(string email)
    {
        DeleteVerifyData(email);
        yield return SignInAndLoadGame(email).ToCoroutine();
        yield return SceneLoadWaitSeconds;
    }

    // 저장값을 미리 넣어 둔 확인은 지우지 않고 이것으로 들어간다.
    public static async UniTask<string> SignInAndLoadGame(string email)
    {
        AccountManager accountManager = AccountManager.Instance;
        var account = new Account(email, Password);
        AuthResult registerResult = await accountManager.Register(account);
        string result = registerResult.IsSuccess ? "가입" : "로그인";
        if (result == "로그인")
        {
            AuthResult logInResult = await accountManager.LogIn(account);
            if (!logInResult.IsSuccess)
            {
                return "로그인 실패";
            }
        }

        await PlayerDataManager.Instance.LoadAsync();
        SceneManager.LoadScene(GameSceneName);
        return result;
    }

    public static IEnumerator SavePlayerData()
    {
        return PlayerDataManager.Instance.SaveAsync().ToCoroutine();
    }

    // 모든 저장 키에 계정 이메일이 들어가므로, 그 글자가 든 키를 지우면 계정의 흔적이 모두 사라진다.
    public static int DeleteVerifyData(string marker = VerifyEmailDomain)
    {
        string path = $@"Software\Unity\UnityEditor\{PlayerSettings.companyName}\{PlayerSettings.productName}";
        using RegistryKey prefsKey = Registry.CurrentUser.OpenSubKey(path);
        if (prefsKey == null)
        {
            return 0;
        }

        int deletedCount = 0;
        foreach (string valueName in prefsKey.GetValueNames())
        {
            if (!valueName.Contains(marker))
            {
                continue;
            }

            PlayerPrefs.DeleteKey(s_hashSuffix.Replace(valueName, string.Empty));
            deletedCount++;
        }

        PlayerPrefs.Save();
        return deletedCount;
    }
}
