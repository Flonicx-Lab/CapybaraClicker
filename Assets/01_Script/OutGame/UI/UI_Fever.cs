using UnityEngine;
using UnityEngine.UI;

// 피버 상태를 화면에 표시한다.
public class UI_Fever : MonoBehaviour
{
    [SerializeField] private Image _gaugeFill; // Image Type이 Filled여야 한다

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
        _gaugeFill.fillAmount = (float)fever.ClickCount / fever.RequiredClickCount;
    }
}
