using UnityEditor;
using UnityEngine;

// U 키로 씬 뷰의 UI 레이어 표시를 켜고 끈다.
internal static class SceneUIToggle
{
    [MenuItem("Tools/Toggle Scene UI _u")]
    private static void Toggle()
    {
        int uiLayer = LayerMask.NameToLayer("UI");
        if (uiLayer < 0)
        {
            return;
        }

        Tools.visibleLayers ^= 1 << uiLayer;
        SceneView.RepaintAll();
    }
}
