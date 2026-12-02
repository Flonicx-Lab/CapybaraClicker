using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 자세를 여러 방향에서 찍어 가로로 이은 PNG로 저장한다. AI가 자세를 눈으로 판정할 때 쓴다.
// 편집 모드에서는 같은 호출 안에서 바뀐 뼈가 스킨 메시에 반영되지 않으므로 메시를 구워서 찍는다.
public static class PoseSnapshot
{
    private const int DefaultSize = 384; // 픽셀
    private const float FieldOfView = 30f; // 도
    // 구운 메시만 찍도록 다른 것이 쓰지 않는 마지막 층에 둔다. 몸 주변 효과 메시가 자세를 가리지 않는다.
    private const int SnapshotLayer = 31;

    public static void Capture(Animator animator, Vector3 focus, Vector3[] directions, Vector3 up, float distance, string path)
    {
        var baked = new List<GameObject>();
        var hidden = new List<SkinnedMeshRenderer>();
        foreach (SkinnedMeshRenderer skin in animator.GetComponentsInChildren<SkinnedMeshRenderer>(false))
        {
            if (!skin.enabled)
            {
                continue;
            }

            var mesh = new Mesh();
            skin.BakeMesh(mesh, true);
            var copy = new GameObject("PoseSnapshotMesh") { hideFlags = HideFlags.HideAndDontSave, layer = SnapshotLayer };
            copy.transform.SetPositionAndRotation(skin.transform.position, skin.transform.rotation);
            copy.AddComponent<MeshFilter>().sharedMesh = mesh;
            copy.AddComponent<MeshRenderer>().sharedMaterials = skin.sharedMaterials;
            skin.enabled = false;
            hidden.Add(skin);
            baked.Add(copy);
        }

        // 손에 쥔 무기처럼 스킨이 아닌 메시도 함께 찍도록 잠시 같은 층으로 옮긴다.
        var movedLayers = new List<(GameObject Target, int Layer)>();
        foreach (MeshRenderer renderer in animator.GetComponentsInChildren<MeshRenderer>(false))
        {
            movedLayers.Add((renderer.gameObject, renderer.gameObject.layer));
            renderer.gameObject.layer = SnapshotLayer;
        }

        var cameraObject = new GameObject("PoseSnapshotCamera") { hideFlags = HideFlags.HideAndDontSave };
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = FieldOfView;
        camera.nearClipPlane = distance * 0.5f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.gray;
        camera.cullingMask = 1 << SnapshotLayer;
        var target = new RenderTexture(DefaultSize, DefaultSize, 24);
        camera.targetTexture = target;
        var image = new Texture2D(DefaultSize * directions.Length, DefaultSize, TextureFormat.RGB24, false);
        for (int i = 0; i < directions.Length; i++)
        {
            cameraObject.transform.position = focus + directions[i].normalized * distance;
            cameraObject.transform.LookAt(focus, up);
            camera.Render();
            RenderTexture.active = target;
            image.ReadPixels(new Rect(0, 0, DefaultSize, DefaultSize), DefaultSize * i, 0);
        }

        image.Apply();
        RenderTexture.active = null;
        File.WriteAllBytes(path, image.EncodeToPNG());

        camera.targetTexture = null;
        Object.DestroyImmediate(image);
        Object.DestroyImmediate(cameraObject);
        Object.DestroyImmediate(target);
        foreach (SkinnedMeshRenderer skin in hidden)
        {
            skin.enabled = true;
        }

        foreach ((GameObject moved, int layer) in movedLayers)
        {
            moved.layer = layer;
        }

        foreach (GameObject copy in baked)
        {
            Object.DestroyImmediate(copy.GetComponent<MeshFilter>().sharedMesh);
            Object.DestroyImmediate(copy);
        }
    }
}
