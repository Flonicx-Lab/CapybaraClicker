using TMPro;
using UnityEditor;

// TMP 동적 폰트의 글자 캐시가 에셋에 저장되어 불필요한 git diff가 생기는 것을 막는다.
// 저장 직전, Play 종료 후, 에디터 종료 직전에 Dynamic 폰트의 캐시만 비운다.
// 첫 표시 끊김을 막으려고 글자를 미리 채워 둔 폰트는 Static으로 둔다. Dynamic이면 미리 채운 글자도 지운다.
[InitializeOnLoad]
internal sealed class DynamicFontCacheCleaner : AssetModificationProcessor
{
    // 해제하지 않는다. 스크립트가 다시 컴파일되면 도메인이 통째로 교체되어 구독도 함께 사라진다.
    static DynamicFontCacheCleaner()
    {
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        EditorApplication.wantsToQuit += OnWantsToQuit;
    }

    // AssetModificationProcessor가 이름으로 찾아 부르는 콜백이다.
    private static string[] OnWillSaveAssets(string[] paths)
    {
        // Play 중에는 화면에 쓰이는 글자를 지우지 않는다.
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            return paths;
        }

        ClearDynamicFontCaches();
        return paths;
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (state != PlayModeStateChange.EnteredEditMode)
        {
            return;
        }

        ClearDynamicFontCaches();
    }

    private static bool OnWantsToQuit()
    {
        if (ClearDynamicFontCaches())
        {
            AssetDatabase.SaveAssets();
        }

        return true;
    }

    private static bool ClearDynamicFontCaches()
    {
        bool isCleared = false;
        foreach (string guid in AssetDatabase.FindAssets("t:TMP_FontAsset", new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            bool hasCache = font.characterTable.Count > 0 || font.glyphTable.Count > 0;
            if (font.atlasPopulationMode != AtlasPopulationMode.Dynamic || !hasCache)
            {
                continue;
            }

            font.ClearFontAssetData();
            EditorUtility.SetDirty(font);
            isCleared = true;
        }

        return isCleared;
    }
}
