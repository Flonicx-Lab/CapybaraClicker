using UnityEngine;

// 일정 간격마다 카피바라를 자동으로 때린다.
public class AutoClicker : MonoBehaviour
{
    [SerializeField] private float _interval = 1f;

    private Capybara _capybara;
    private float _elapsed;

    private void Awake()
    {
        _capybara = FindAnyObjectByType<Capybara>();
    }

    private void Update()
    {
        if (_capybara == null)
        {
            return;
        }

        HitOnInterval();
    }

    private void HitOnInterval()
    {
        _elapsed += Time.deltaTime;

        if (_elapsed < _interval)
        {
            return;
        }

        _elapsed = 0f;
        _capybara.Hit(UpgradeManager.Instance.AutoPower, _capybara.transform.position, ClickType.Auto);
    }
}