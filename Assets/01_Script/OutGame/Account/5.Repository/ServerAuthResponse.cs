using System;
using UnityEngine;

// 서버가 발급한 인증 토큰을 로그인 결과로 전달한다.
[Serializable]
public class ServerAuthResponse
{
    [SerializeField] private string _accessToken;

    public string AccessToken => _accessToken;
}
