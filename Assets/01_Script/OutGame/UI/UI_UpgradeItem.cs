using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 업그레이드 한 항목의 UI 표시와 구매 버튼 입력을 처리한다.
public class UI_UpgradeItem : MonoBehaviour
{
    private const string MaxCostText = "MAX";

    [SerializeField] private UpgradeType _upgradeType;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _costText;
    [SerializeField] private Button _buyButton;

    private PurchaseUpgradeUseCase _purchaseUpgradeUseCase;
    private IReadOnlyUpgrade _upgrade;

    private void Start()
    {
        _purchaseUpgradeUseCase = new PurchaseUpgradeUseCase();
        _upgrade = UpgradeManager.Instance.Get(_upgradeType);
        UpgradeManager.Instance.OnUpgradeChanged += OnUpgradeChanged;
        CurrencyManager.Instance.OnCurrencyChanged += OnCurrencyChanged;
        _buyButton.onClick.AddListener(OnBuyButtonClicked);
        Refresh();
    }

    private void OnDestroy()
    {
        if (UpgradeManager.Instance != null)
        {
            UpgradeManager.Instance.OnUpgradeChanged -= OnUpgradeChanged;
        }

        if (CurrencyManager.Instance != null)
        {
            CurrencyManager.Instance.OnCurrencyChanged -= OnCurrencyChanged;
        }

        if (_buyButton != null)
        {
            _buyButton.onClick.RemoveListener(OnBuyButtonClicked);
        }
    }

    private void OnUpgradeChanged(IReadOnlyUpgrade upgrade)
    {
        if (upgrade == null || upgrade.Type != _upgradeType)
        {
            return;
        }

        _upgrade = upgrade;
        Refresh();
    }

    private void OnCurrencyChanged(CurrencyType type)
    {
        if (type != _upgrade.Spec.CostCurrencyType)
        {
            return;
        }

        Refresh();
    }

    private void Refresh()
    {
        // 레벨을 "Lv.3" 형식으로 적는다.
        _levelText.text = $"Lv.{_upgrade.Level}";

        // 이름은 기획 값의 이름을 적는다.
        _nameText.text = _upgrade.Spec.Name;

        // 설명 형식의 {0}에 지금 효과를 넣어 적는다.
        _descriptionText.text =
            string.Format(_upgrade.Spec.DescriptionFormat, _upgrade.CurrentEffect.ToFormattedString());

        // 최대 레벨이면 MAX, 아니면 다음 레벨의 비용을 적는다.
        _costText.text = _upgrade.IsMaxLevel ? MaxCostText : _upgrade.CurrentCost.ToString();
        _buyButton.interactable = _purchaseUpgradeUseCase.CanExecute(_upgradeType);
    }

    private void OnBuyButtonClicked()
    {
        _purchaseUpgradeUseCase.ExecuteAsync(_upgradeType).Forget();
        // 요청을 보내자마자 대기 중 상태로 버튼을 비활성화한다.
        Refresh();
    }
}