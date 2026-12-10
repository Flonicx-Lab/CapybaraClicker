using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 한 칸의 일차, 수량, 재화 아이콘을 표시한다.
public class UI_AttendanceSlot : MonoBehaviour
{
    // 프리팹에서 Amount에 Linked로 이어져 있어 둘째 줄은 Amount 자리에 보인다.
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private Image _currencyIcon;
    [SerializeField] private GameObject _check;

    public void SetReward(int dayNumber, Currency reward, Sprite icon)
    {
        string currencyName = reward.Type == CurrencyType.Gold ? "골드" : "젬";
        _dayText.text = $"{dayNumber}일차\n+{reward} {currencyName}";
        _currencyIcon.sprite = icon;
    }

    public void SetClaimed(bool isClaimed)
    {
        _check.SetActive(isClaimed);
    }
}
