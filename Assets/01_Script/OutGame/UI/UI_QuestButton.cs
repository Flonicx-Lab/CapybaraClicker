using UnityEngine;
using UnityEngine.UI;

// 퀘스트 버튼을 누르면 퀘스트창을 연다.
[RequireComponent(typeof(Button))]
public class UI_QuestButton : MonoBehaviour
{
    [SerializeField] private UI_QuestPopup _popup;

    private Button _button;

    private void Awake()
    {
        _button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        _button.onClick.AddListener(OnButtonClicked);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(OnButtonClicked);
    }

    private void OnButtonClicked()
    {
        _popup.gameObject.SetActive(true);
    }
}
