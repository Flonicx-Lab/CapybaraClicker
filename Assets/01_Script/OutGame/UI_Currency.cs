using TMPro;
using UnityEngine;

// 재화가 바뀔 때마다 골드와 젬 표시를 갱신한다.
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void Start()
    {
        CurrencyManager.Instance.OnCurrencyChanged += Refresh;
        Refresh();
    }

    private void OnDestroy()
    {
        // 종료 시 CurrencyManager가 먼저 파괴됐을 수 있다.
        if (CurrencyManager.Instance == null)
        {
            return;
        }

        CurrencyManager.Instance.OnCurrencyChanged -= Refresh;
    }

    public void Refresh()
    {
        _goldText.text = CurrencyManager.Instance.Gold.ToFormattedString();
        _gemText.text = CurrencyManager.Instance.Gem.ToString("N0");
    }
}
