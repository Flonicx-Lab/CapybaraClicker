using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 하루 칸의 보상과 진행 상태를 표시한다.
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _dayText; // 넘친 둘째 줄은 프리팹에서 연결한 Amount 글에 표시된다.
    [SerializeField] private Image _iconImage;
    [SerializeField] private GameObject _highlight;
    [SerializeField] private GameObject _check;

    public void SetReward(int dayNumber, Currency reward, Sprite icon)
    {
        string currencyName = reward.Type == CurrencyType.Gold ? "골드" : "젬";

        _dayText.text = $"{dayNumber}일차\n+{reward} {currencyName}";
        _iconImage.sprite = icon;
    }

    public void SetState(bool isChecked, bool isHighlighted)
    {
        _check.SetActive(isChecked);
        _highlight.SetActive(isHighlighted);
    }
}
