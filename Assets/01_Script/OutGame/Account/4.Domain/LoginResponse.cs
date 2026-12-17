using System;
using UnityEngine;

// 로그인 응답 JSON에서 액세스 토큰과 이메일을 받아 담는다.
[Serializable]
public class LoginResponse
{
    [SerializeField] private string _accessToken;
    [SerializeField] private string _email;
}
