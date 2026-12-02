using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

// 선택한 오브젝트들의 이름을 활성 오브젝트 이름 뒤에 번호를 붙인 형태로 한 번에 바꾼다.
internal static class BatchRenamer
{
    // 다시 실행해도 Slot_1_1처럼 번호가 겹치지 않게 기존 번호를 떼어 낸다.
    private static readonly Regex s_numberSuffix = new(@"_\d+$");

    [MenuItem("Tools/Batch Rename #F2")]
    private static void Rename()
    {
        Object active = Selection.activeObject;
        if (active == null)
        {
            return;
        }

        string baseName = s_numberSuffix.Replace(active.name, string.Empty);
        if (EditorUtility.IsPersistent(active))
        {
            RenameAssets(baseName);
            return;
        }

        RenameSceneObjects(baseName);
    }

    private static void RenameAssets(string baseName)
    {
        string[] paths = System.Array.ConvertAll(Selection.assetGUIDs, AssetDatabase.GUIDToAssetPath);

        // Project 창과 같은 순서로 번호를 매긴다.
        System.Array.Sort(paths, EditorUtility.NaturalCompare);
        for (int i = 0; i < paths.Length; i++)
        {
            string error = AssetDatabase.RenameAsset(paths[i], $"{baseName}_{i + 1}");
            if (string.IsNullOrEmpty(error))
            {
                continue;
            }

            Debug.LogError(
                $"이름 바꾸기 실패: {paths[i]}. {error} 같은 이름의 에셋을 먼저 정리한 뒤 다시 실행한다.",
                AssetDatabase.LoadMainAssetAtPath(paths[i]));
        }
    }

    private static void RenameSceneObjects(string baseName)
    {
        GameObject[] gameObjects = Selection.gameObjects;
        System.Array.Sort(gameObjects, CompareHierarchyOrder);
        Undo.RecordObjects(gameObjects, "Batch Rename");
        for (int i = 0; i < gameObjects.Length; i++)
        {
            gameObjects[i].name = $"{baseName}_{i + 1}";
        }
    }

    private static int CompareHierarchyOrder(GameObject first, GameObject second)
    {
        List<int> firstPath = GetSiblingPath(first.transform);
        List<int> secondPath = GetSiblingPath(second.transform);
        int sharedDepth = Mathf.Min(firstPath.Count, secondPath.Count);
        for (int i = 0; i < sharedDepth; i++)
        {
            if (firstPath[i] != secondPath[i])
            {
                return firstPath[i].CompareTo(secondPath[i]);
            }
        }

        return firstPath.Count.CompareTo(secondPath.Count);
    }

    private static List<int> GetSiblingPath(Transform transform)
    {
        var path = new List<int>();
        for (Transform current = transform; current != null; current = current.parent)
        {
            path.Insert(0, current.GetSiblingIndex());
        }

        return path;
    }
}
