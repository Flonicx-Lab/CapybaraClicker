using System;
using TMPro;
using UnityEngine;

// 재화가 바뀔 때마다 연결된 재화 UI 텍스트를 갱신한다.
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private CurrencySlot[] _slots;

    private readonly TextMeshProUGUI[] _textsByType = new TextMeshProUGUI[(int)CurrencyType.Count];
    private readonly bool[] _isHeldByType = new bool[(int)CurrencyType.Count];

    private void Awake()
    {
        if (_slots == null)
        {
            return;
        }

        foreach (CurrencySlot slot in _slots)
        {
            int index = (int)slot.Type;
            if (index < 0 || index >= _textsByType.Length)
            {
                continue;
            }

            _textsByType[index] = slot.Text;
        }
    }

    private void Start()
    {
        CurrencyManager.Instance.OnCurrencyChanged += OnCurrencyChanged;
        Refresh();
    }

    private void OnDestroy()
    {
        // 종료 시 CurrencyManager가 먼저 파괴됐을 수 있다.
        if (CurrencyManager.Instance == null)
        {
            return;
        }

        CurrencyManager.Instance.OnCurrencyChanged -= OnCurrencyChanged;
    }

    // 룰렛이 도는 동안 결과가 미리 보이지 않게, 이 종류의 숫자 갱신을 멈춘다.
    public void HoldDisplay(CurrencyType type)
    {
        _isHeldByType[(int)type] = true;
    }

    public void ReleaseDisplay(CurrencyType type)
    {
        _isHeldByType[(int)type] = false;
        UpdateText(type);
    }

    public void Refresh()
    {
        for (int i = 0; i < _textsByType.Length; i++)
        {
            UpdateText((CurrencyType)i);
        }
    }

    private void OnCurrencyChanged(CurrencyType type)
    {
        UpdateText(type);
    }

    private void UpdateText(CurrencyType type)
    {
        int index = (int)type;
        if (index < 0 || index >= _textsByType.Length || _isHeldByType[index])
        {
            return;
        }

        TextMeshProUGUI text = _textsByType[index];
        if (text == null)
        {
            return;
        }

        text.text = CurrencyManager.Instance.Get(type).ToFormattedString();
    }

    [Serializable]
    private struct CurrencySlot
    {
        [SerializeField] private CurrencyType _type;
        [SerializeField] private TextMeshProUGUI _text;

        public CurrencyType Type => _type;
        public TextMeshProUGUI Text => _text;
    }
}