using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// 코루틴으로 커피 만들기를 실행해 비동기 방식을 학습하는 테스트
public class TaskTest : MonoBehaviour
{
    public Transform Cube;

    private void Start()
    {
        Debug.Log("스타벅스에 오신 것을 환영합니다");
    }

    private void Update()
    {
        Cube.Rotate(new Vector3(0, 0, 90f * Time.deltaTime));
        if (Pointer.current.press.wasReleasedThisFrame)
        {

            StartCoroutine(MakeCoffee_Coroutine());

            // 코루틴은 유니티에서 지원하는 비동기 함수 실행 방식
            // 여러 프레임에 걸쳐 뭔가 연출할 때
            // 시간이 오래 걸리는 작업이 끝날 때 까지 게임을 멈추지 않기 위해
            // - 시간 복잡도가 높은 연산(반복문이 많다.)
            // - 씬 전환같은 리소스 로딩
            // - IO 작업 (파일 입출력)
            // - 네트워크 통신 (인증, 데이터, 로직 등등)

            // 그러나 코루틴의 한계
            // 함수의 결과값을 반환 받을 수 없다. (대안으로 콜백을 사용한다.)
            // 콜백 지옥이 생긴다 => 설명이 복잡해진다.
            // 코루틴은 MonoBehaviour를 상속하는 클래스 내부에서만 쓸 수 있다.
        }
    }

    private void MakeCoffee()
    {
        long sum = 0;

        for (long i = 0; i < 10000000000; i++)
        {
            sum += i;
        }

        Debug.Log("2. 커피가 완성 됐습니다!");
    }

    private IEnumerator MakeCoffee_Coroutine()
    {
        long sum = 0;

        for (long i = 0; i < 50000000000; i++)
        {
            sum += i;
        }

        yield return null;

        Debug.Log("2. 커피가 완성 됐습니다!");
    }
}