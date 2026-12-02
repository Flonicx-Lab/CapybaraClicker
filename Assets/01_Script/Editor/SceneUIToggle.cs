using UnityEditor;
using UnityEngine;

namespace CapybaraClicker.Editor
{
    /// <summary>
    /// U 키로 씬 뷰의 UI 레이어 가시성을 즉시 토글한다.
    /// </summary>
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
}
