using UnityEditor;
using UnityEditor.SceneManagement;

// Play 모드에 들어가기 직전에 열린 씬을 저장해 에디터 비정상 종료로 씬 작업을 잃지 않게 한다.
[InitializeOnLoad]
internal static class PlayModeSceneSaver
{
    // 해제하지 않는다. 스크립트가 다시 컴파일되면 도메인이 통째로 교체되어 구독도 함께 사라진다.
    static PlayModeSceneSaver()
    {
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.ExitingEditMode)
        {
            return;
        }

        EditorSceneManager.SaveOpenScenes();
    }
}
