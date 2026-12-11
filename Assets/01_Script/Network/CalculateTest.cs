using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public enum OperationType
{
    add,
    sub,
    mul,
    div
}

// 목표 : 웹 (HTTP)서버가 제공해주는 텍스트를 받아온다.
public class CalculateTest : MonoBehaviour
{
    [SerializeField] public string _url = "http://127.0.0.1:8000/calculate";
    [SerializeField] public string _operation = "add"; // add,sub,mul,div
    [SerializeField] public int _number1 = 30;
    [SerializeField] public int _number2 = 50;
    [SerializeField] private TMP_InputField _number1InputField;
    [SerializeField] private TMP_InputField _number2InputField;
    [SerializeField] private Button _addButton;
    [SerializeField] private Button _subButton;
    [SerializeField] private Button _mulButton;
    [SerializeField] private Button _divButton;
    [SerializeField] private TMP_Text _resultText;

    private string _input1;
    private string _input2;

    private void Start()
    {
        _addButton.onClick.AddListener(() => OnButtonClicked(OperationType.add));

        _subButton.onClick.AddListener(() => OnButtonClicked(OperationType.sub));

        _mulButton.onClick.AddListener(() => OnButtonClicked(OperationType.mul));

        _divButton.onClick.AddListener(() => OnButtonClicked(OperationType.div));
    }

    private void OnButtonClicked(OperationType operation)
    {
        _input1 = _number1InputField.text;
        _input2 = _number2InputField.text;

        if (!int.TryParse(_input1, out _number1) || !int.TryParse(_input2, out _number2))
        {
            Debug.Log("숫자를 입력하세요");
            return;
        }

        StartCoroutine(GetCalculate(_number1, _number2, operation));
    }

    private IEnumerator GetCalculate(int number1, int number2, OperationType operation)
    {
        // HTTP 웹 서버는
        // 요청(Request)를 보내면
        // 응답(Response)를 주는 약속을 가지고 있다.

        // 매개변수 파라미터
        string finalUrl = $"{_url}/{operation}?number1={number1}&number2={number2}";

        // 1. 주소로 보낼 요청 객체를 만든다.
        var request = UnityWebRequest.Get(finalUrl);

        // 2. 요청을 보낸다. (함수를 실행한다.) 응답을 비동기로 기다린다.
        yield return request.SendWebRequest();

        // 3. 요청이 실패한다면 이유를 확인한다.
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"숫자를 받지 못했습니다. {request.result},{request.error}");
            yield break;
        }


        // . 응답의 데이터를 확인한다.
        Debug.Log(request.downloadHandler.text);
        _resultText.text = request.downloadHandler.text;
    }
}