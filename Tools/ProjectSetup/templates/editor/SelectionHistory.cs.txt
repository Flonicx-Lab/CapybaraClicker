using System.Collections.Generic;
using UnityEditor;
using Object = UnityEngine.Object;

// 선택 기록을 남겨 Alt+방향키로 이전 선택과 다음 선택 사이를 오가게 한다.
[InitializeOnLoad]
internal static class SelectionHistory
{
    private const int MaxEntryCount = 50;

    private static readonly List<Object[]> s_entries = new();
    private static int s_index = -1;

    // 해제하지 않는다. 스크립트가 다시 컴파일되면 도메인이 통째로 교체되어 구독도 함께 사라진다.
    static SelectionHistory()
    {
        Selection.selectionChanged += OnSelectionChanged;
    }

    [MenuItem("Tools/Selection History/Back &LEFT")]
    private static void Back()
    {
        Move(-1);
    }

    [MenuItem("Tools/Selection History/Forward &RIGHT")]
    private static void Forward()
    {
        Move(1);
    }

    private static void OnSelectionChanged()
    {
        Object[] objects = Selection.objects;
        if (objects.Length == 0)
        {
            return;
        }

        // 이동으로 생긴 선택 변경은 현재 기록과 같으므로 새로 쌓지 않는다.
        if (IsCurrentEntry(objects))
        {
            return;
        }

        s_entries.RemoveRange(s_index + 1, s_entries.Count - s_index - 1);
        s_entries.Add(objects);
        if (s_entries.Count > MaxEntryCount)
        {
            s_entries.RemoveAt(0);
        }

        s_index = s_entries.Count - 1;
    }

    private static bool IsCurrentEntry(Object[] objects)
    {
        if (s_index < 0)
        {
            return false;
        }

        Object[] entry = s_entries[s_index];
        if (entry.Length != objects.Length)
        {
            return false;
        }

        for (int i = 0; i < entry.Length; i++)
        {
            if (entry[i] != objects[i])
            {
                return false;
            }
        }

        return true;
    }

    private static void Move(int step)
    {
        for (int index = s_index + step; index >= 0 && index < s_entries.Count; index += step)
        {
            Object[] liveObjects = System.Array.FindAll(s_entries[index], entryObject => entryObject != null);
            if (liveObjects.Length == 0)
            {
                continue;
            }

            s_entries[index] = liveObjects;
            s_index = index;
            Selection.objects = liveObjects;
            return;
        }
    }
}
