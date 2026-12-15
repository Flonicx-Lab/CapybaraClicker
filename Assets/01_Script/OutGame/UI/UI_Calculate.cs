using System;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

// Calculate/Add가 반환해주는 JSON <-> Class 직렬화 객체
[Serializable]
public class CalculateResult
{
    public float result;
}

public class UI_Calculate : MonoBehaviour
{
    public enum OperationType
    {
        Add,
        Sub,
        Mul,
        Div
    }

    [SerializeField] private string _url = "http://127.0.0.1:8000/calculate";

    [SerializeField] private TMP_InputField _number1Input;
    [SerializeField] private TMP_InputField _number2Input;
    [SerializeField] private Button _addButton;
    [SerializeField] private Button _subButton;
    [SerializeField] private Button _mulButton;
    [SerializeField] private Button _divButton;
    [SerializeField] private TextMeshProUGUI _resultText;

    private void Start()
    {
        _addButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Add));
        _subButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Sub));
        _mulButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Mul));
        _divButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Div));
    }

    private async void OnOperationButtonClick(OperationType type)
    {
        int number1 = int.Parse(_number1Input.text);
        int number2 = int.Parse(_number2Input.text);

        // 결과값을 네트워크로 받아오고
        string result = await GetCalculateAsync(number1, number2, type);

        // 그 결과값을 UI에 적용하고싶다.
        CalculateResult calculateResult = JsonUtility.FromJson<CalculateResult>(result);
        _resultText.text = calculateResult.result.ToString();
    }

    private async Task<string> GetCalculateAsync(int number1, int number2, OperationType type)
    {
        // 매개변수 파라미터
        string finalUrl = $"{_url}/{type.ToString().ToLower()}?number1={number1}&number2={number2}";

        // 주소로 보낼 요청 객체를 만든다.
        var request = UnityWebRequest.Get(finalUrl);

        // 요청을 보낸다. 응답을 비동기로 기다린다.
        await request.SendWebRequest();

        // 요청이 실패한다면 이유를 확인하다.
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"텍스트를 받지 못했습니다: {request.result}, {request.error}");
            return null;
        }

        return request.downloadHandler.text;
    }
}