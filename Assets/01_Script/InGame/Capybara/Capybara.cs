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
        CurrencyManager.Instance.Add(CurrencyType.Gold, dealtDamage);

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