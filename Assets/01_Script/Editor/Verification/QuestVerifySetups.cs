using System.Collections;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

// 퀘스트 검증 항목의 사전 준비: 저장값을 지운 검증 계정으로 들어가 사령관이 바로 볼 상태까지 만든다.
public static class QuestVerifySetups
{
    private const float StepWaitSeconds = 0.6f;
    private const int ClicksBeforeWatch = 45; // 클릭 줄 1단계 목표 50의 직전까지 미리 채운다
    private const int WatchedClickCount = 5;
    private const int ClicksToCompleteClickQuest = 1500; // 클릭 줄 5단계 목표

    [VerifySetup("quest-claimable")]
    public static IEnumerator ShowClickQuestBecomingClaimable()
    {
        yield return VerifyGameEntry.EnterFresh(VerifyGameEntry.HumanEmail);
        Object.FindFirstObjectByType<UI_QuestButton>().GetComponent<Button>().onClick.Invoke();
        Capybara capybara = Object.FindFirstObjectByType<Capybara>();
        for (int i = 0; i < ClicksBeforeWatch; i++)
        {
            capybara.Hit(1d, Vector2.zero, ClickType.Manual);
        }

        yield return "퀘스트창을 열고 클릭 줄을 45/50까지 채웠습니다. 이어서 다섯 번 클릭합니다.";
        for (int i = 0; i < WatchedClickCount; i++)
        {
            yield return StepWaitSeconds;
            capybara.Hit(1d, Vector2.zero, ClickType.Manual);
        }

        yield return "클릭 줄이 수령 가능 상태가 되었습니다.";
    }

    [VerifySetup("quest-completed")]
    public static IEnumerator ShowCompletedClickQuest()
    {
        yield return VerifyGameEntry.EnterFresh(VerifyGameEntry.HumanEmail);
        Object.FindFirstObjectByType<UI_QuestButton>().GetComponent<Button>().onClick.Invoke();
        Capybara capybara = Object.FindFirstObjectByType<Capybara>();
        for (int i = 0; i < ClicksToCompleteClickQuest; i++)
        {
            capybara.Hit(1d, Vector2.zero, ClickType.Manual);
        }

        // 서버는 흐른 시간만큼만 클릭을 인정하므로 한 번에 넣은 클릭은 일부만 남는다.
        yield return new ClaimAllQuestsUseCase().ExecuteAsync().ToCoroutine();

        yield return "퀘스트창을 열고 클릭 줄의 다섯 단계를 모두 받았습니다.";
    }
}
