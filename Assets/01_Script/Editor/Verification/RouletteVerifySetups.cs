using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// 룰렛 검증 항목의 사전 준비: 저장값을 지운 검증 계정으로 들어가 사령관이 바로 볼 상태까지 만든다.
public static class RouletteVerifySetups
{
    private const float PopupOpenWaitSeconds = 0.5f;

    [VerifySetup("roulette-open")]
    public static IEnumerator OpenPopup()
    {
        yield return VerifyGameEntry.EnterFresh(VerifyGameEntry.HumanEmail);
        OpenPopupWindow();
        yield return "룰렛창을 열었습니다.";
    }

    [VerifySetup("roulette-spin")]
    public static IEnumerator OpenPopupAndSpin()
    {
        yield return VerifyGameEntry.EnterFresh(VerifyGameEntry.HumanEmail);
        UI_RoulettePopup popup = OpenPopupWindow();
        yield return PopupOpenWaitSeconds;
        var serializedPopup = new SerializedObject(popup);
        var spinButton = (Button)serializedPopup.FindProperty("_spinButton").objectReferenceValue;
        spinButton.onClick.Invoke();
        yield return "룰렛을 돌렸습니다.";
    }

    private static UI_RoulettePopup OpenPopupWindow()
    {
        UI_RoulettePopup popup = Object.FindFirstObjectByType<UI_RoulettePopup>(FindObjectsInactive.Include);
        popup.gameObject.SetActive(true);
        return popup;
    }
}
