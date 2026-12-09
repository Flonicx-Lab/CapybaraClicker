using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 룰렛 검증 항목의 사전 준비: 로그인하고 하루 횟수를 초기화한 뒤, 사령관이 바로 볼 상태까지 만든다.
public static class RouletteVerifySetups
{
    private const string VerifyEmail = "verify.human@test.local";
    private const string VerifyPassword = "Verify1234!";
    private const string GameSceneName = "GameScene";
    private const float SceneLoadWaitSeconds = 1f;
    private const float PopupOpenWaitSeconds = 0.5f;

    [VerifySetup("roulette-open")]
    public static IEnumerator OpenPopup()
    {
        yield return EnterGame();
        OpenPopupWindow();
        yield return "룰렛창을 열었습니다.";
    }

    [VerifySetup("roulette-spin")]
    public static IEnumerator OpenPopupAndSpin()
    {
        yield return EnterGame();
        UI_RoulettePopup popup = OpenPopupWindow();
        yield return PopupOpenWaitSeconds;
        var serializedPopup = new SerializedObject(popup);
        var spinButton = (Button)serializedPopup.FindProperty("_spinButton").objectReferenceValue;
        spinButton.onClick.Invoke();
        yield return "룰렛을 돌렸습니다.";
    }

    // 같은 계정을 재사용하고, 횟수를 써 버린 상태로 시작하지 않게 룰렛 저장값만 지운다.
    private static IEnumerator EnterGame()
    {
        AccountManager accountManager = AccountManager.Instance;
        var account = new Account(VerifyEmail, VerifyPassword);
        if (!accountManager.Register(account).IsSuccess)
        {
            accountManager.LogIn(account);
        }

        PlayerPrefs.DeleteKey($"{VerifyEmail}_Roulette_Date");
        PlayerPrefs.DeleteKey($"{VerifyEmail}_Roulette_Count");
        PlayerPrefs.Save();

        SceneManager.LoadScene(GameSceneName);
        yield return SceneLoadWaitSeconds;
    }

    private static UI_RoulettePopup OpenPopupWindow()
    {
        UI_RoulettePopup popup = Object.FindFirstObjectByType<UI_RoulettePopup>(FindObjectsInactive.Include);
        popup.gameObject.SetActive(true);
        return popup;
    }
}
