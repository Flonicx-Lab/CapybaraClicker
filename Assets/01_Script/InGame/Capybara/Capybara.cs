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
        CurrencyManager.Instance.Add(CurrencyType.Gold, damage);

        if (clickType == ClickType.Manual)
        {
            FeverManager.Instance.RecordManualClick();
        }

        if (_feedbackContainer != null)
        {
            var clickInfo = new ClickInfo(damage, hitPosition, clickType);
            _feedbackContainer.PlayAll(clickInfo);
        }
    }
}