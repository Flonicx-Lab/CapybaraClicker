using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

// Task로 커피 만들기를 실행해 비동기 방식을 학습하는 테스트
public class TaskTest2 : MonoBehaviour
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
            // Task: "현재 비동기로 실행 할 작업(함수)"을 나타내는 클래스
            // Task - 반환값이 없는 작업
            // Task<T> - T를 반환하는 작업

            var task1 = new Task<long>(MakeCoffee);
            task1.Start(); // 실행을 비동기로 한다! -> 미래에 완료

            // 태스크의 장점은 비동기 함수를 동기 함수처럼 쓸 수 있다.
        }
    }

    private long MakeCoffee()
    {
        long sum = 0;

        for (long i = 0; i < 50000000000; i++)
        {
            sum += i;
        }

        Debug.Log("2. 커피가 완성 됐습니다!");
        return sum;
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