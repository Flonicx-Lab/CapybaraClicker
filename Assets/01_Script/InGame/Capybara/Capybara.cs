using UnityEngine;

// 클릭을 하면 카피바라 맞고 싶다.
public class Capybara : MonoBehaviour
{
    private FeedbackContainer _feedbackContainer;

    private void Awake()
    {
        _feedbackContainer = GetComponentInChildren<FeedbackContainer>();
    }

    public void Hit(double damage, Vector2 hitPosition, ClickType clickType)
    {
        // 기록보다 먼저 곱해야 피버를 켜는 클릭이 평소 데미지로 남는다.
        double dealtDamage = damage * FeverManager.Instance.Fever.DamageMultiplier;
        CurrencyManager.Instance.AddIncome(dealtDamage, clickType == ClickType.Manual);
        // 클릭과 자동 수입만 골드 획득량 퀘스트에 센다. 보상 골드는 이 경로를 거치지 않는다.
        QuestManager.Instance.Record(QuestType.GoldEarned, dealtDamage);

        if (clickType == ClickType.Manual)
        {
            FeverManager.Instance.RecordManualClick();
            QuestManager.Instance.Record(QuestType.Click, 1d);
        }

        if (_feedbackContainer != null)
        {
            var clickInfo = new ClickInfo(dealtDamage, hitPosition, clickType);
            _feedbackContainer.PlayAll(clickInfo);
        }
    }
}