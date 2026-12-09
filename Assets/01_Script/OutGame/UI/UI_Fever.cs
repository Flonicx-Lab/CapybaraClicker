using UnityEngine;
using UnityEngine.UI;

// 피버 상태를 화면에 표시한다.
public class UI_Fever : MonoBehaviour
{
    [Header("막대")]
    [SerializeField] private Image _gaugeFill; // Image Type이 Filled여야 한다
    [SerializeField] private Sprite _activeFillSprite; // 채움 그림이 초록색이라 색 곱셈 대신 그림을 바꾼다

    [Header("피버 중에만 보이는 것")]
    [SerializeField] private GameObject _icon;
    [SerializeField] private GameObject _effect;

    private Sprite _normalFillSprite;

    private void Awake()
    {
        _normalFillSprite = _gaugeFill.sprite;
    }

    private void Start()
    {
        FeverManager.Instance.OnFeverChanged += Refresh;
        Refresh(FeverManager.Instance.Fever);
    }

    private void OnDestroy()
    {
        // 종료 시 FeverManager가 먼저 파괴됐을 수 있다.
        if (FeverManager.Instance == null)
        {
            return;
        }

        FeverManager.Instance.OnFeverChanged -= Refresh;
    }

    private void Refresh(IReadOnlyFever fever)
    {
        _gaugeFill.fillAmount = fever.IsActive
            ? fever.RemainingTime / fever.Duration
            : (float)fever.ClickCount / fever.RequiredClickCount;
        _gaugeFill.sprite = fever.IsActive ? _activeFillSprite : _normalFillSprite;
        _icon.SetActive(fever.IsActive);
        _effect.SetActive(fever.IsActive);
    }
}
