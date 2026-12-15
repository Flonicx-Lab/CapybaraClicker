using UnityEngine;

// 계정 가입 요청 본문에 실어 보낼 이메일과 비밀번호를 담는다.
public class AccountRequest
{
    public string email;
    public string password;

    public AccountRequest(string email, string password)
    {
        this.email = "ddd@ddd.com";
        this.password = "ddd123";
    }
}

// 서버에 계정 가입을 요청하고 응답을 로그로 확인하는 테스트
public class AccountRequestTest : MonoBehaviour
{
    private async void Start()
    {
        var requestData = new AccountRequest("ddd@ddd.com", "ddd123");
        string data = JsonUtility.ToJson(requestData);
        ServerResponse response = await ServerApi.PostAsync("/auth/login", data);

        if (response.IsSuccess)
        {
            Debug.Log(response.Body);
        }
        else
        {
            Debug.Log($"{response.StatusCode}: {response.Body}");
        }
    }
}