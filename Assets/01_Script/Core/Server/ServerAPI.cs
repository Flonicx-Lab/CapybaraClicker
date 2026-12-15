using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// 게임 API 서버에 요청을 보내고 응답(ServerResponse)를 반환하는 정적 클래스
public static class ServerApi
{
    private const string BaseUrl = "http://127.0.0.1:8000";

    public static async UniTask<ServerResponse> GetAsync(string path)
    {
        // 주소와 경로를 합쳐서 최종 주소를 만든다.
        string finalUrl = BaseUrl + path;

        // Get 요청을 만든다.
        using (var request = UnityWebRequest.Get(finalUrl))
        {
            // 요청을 보낸다.
            await request.SendWebRequest().ToUniTask();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"서버 요청에 실패했습니다. {path}, {request.error}");
            }

            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }

    public static async UniTask<ServerResponse> PostAsync(string path, string json)
    {
        string finalUrl = BaseUrl + path;

        // Post 요청을 만든다.
        using (var request = UnityWebRequest.Post(finalUrl, json, "application/json"))
        {
            // 요청을 보낸다.
            try
            {
                await request.SendWebRequest().ToUniTask();
            }
            catch (Exception e)
            {
                Debug.LogError($"서버 요청에 실패했습니다. {path}, {e.Message}");
            }

            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }
}