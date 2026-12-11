using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

// 목표 : 웹 (HTTP)서버가 제공해주는 텍스트를 받아온다.
public class ImageRequestTest : MonoBehaviour
{
    [SerializeField]
    public string _url =
        "https://thumb.wikimedia.org/wikipedia/ko/thumb/a/a6/Pok%C3%A9mon_Pikachu_art.png/250px-Pok%C3%A9mon_Pikachu_art.png?utm_source=ko.wikipedia.org&utm_campaign=parser&utm_content=thumbnail";
    [SerializeField] private RawImage _rawImage;

    private void Start()
    {
        StartCoroutine(GetTexture());
    }

    private IEnumerator GetTexture()
    {
        // HTTP 웹 서버는
        // 요청(Request)를 보내면
        // 응답(Response)를 주는 약속을 가지고 있다.

        // 1. 주소로 보낼 요청 객체를 만든다.
        UnityWebRequest request = UnityWebRequestTexture.GetTexture(_url);

        // 2. 요청을 보낸다. (함수를 실행한다.) 응답을 비동기로 기다린다.
        yield return request.SendWebRequest();

        // 3. 요청이 실패한다면 이유를 확인한다.
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"이미지를 받지 못했습니다. {request.result},{request.error}");
            yield break;
        }


        // . 응답의 데이터를 확인한다.
        _rawImage.texture = DownloadHandlerTexture.GetContent(request);

        // 텍스처 크기확인
        Debug.Log(_rawImage.texture.width + "x" + _rawImage.texture.height);

        //텍스처 크기에 맞게 이미지 게임오브젝트 크기 변경
        _rawImage.SetNativeSize();
    }
}