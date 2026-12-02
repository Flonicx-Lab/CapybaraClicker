using UnityEngine;

// 씬에 하나만 존재하는 MonoBehaviour의 싱글톤 생성 틀을 제공한다.
public abstract class SingletonBehaviour<T> : MonoBehaviour where T : SingletonBehaviour<T>
{
    public static T Instance { get; private set; }

    // 상속한 클래스가 Awake를 만들면 override 후 base.Awake()를 먼저 호출해야 한다.
    protected virtual void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return; // Destroy는 프레임 끝에 실행되므로 생략하지 않는다
        }

        Instance = (T)this;
    }
}
