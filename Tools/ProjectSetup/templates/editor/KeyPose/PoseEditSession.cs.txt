using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// 자세 편집용 캐릭터 복사본과, 복사본 뼈를 바꾸는 조작의 되돌리기 기록을 맡는다.
// 복사본은 DontSave라 씬에 저장되지 않고 재컴파일 뒤에도 남는다.
public static class PoseEditSession
{
    private const float CopyOffset = 2f; // m

    // 씬 캐릭터의 복사본을 옆에 세운다. 손에 든 물건 같은 자식도 함께 복사된다. 자세는 부르는 쪽이 입힌다.
    public static Animator CreateCopy(string objectName, Animator source)
    {
        DestroyCopy(objectName);
        GameObject copy = Object.Instantiate(source.gameObject);
        copy.name = objectName;
        copy.hideFlags = HideFlags.DontSave;
        copy.transform.position += Vector3.right * CopyOffset;

        foreach (Behaviour behaviour in copy.GetComponentsInChildren<Behaviour>(true))
        {
            behaviour.enabled = false;
        }

        Animator animator = copy.GetComponent<Animator>();
        AlignCopyUpright(animator);
        return animator;
    }

    // 키포즈는 근육만 편집하므로 실행 중 원본에서 남은 루트 기울기를 기준으로 가져오지 않는다.
    // 팔·손 등 근육값과 저장된 키는 바꾸지 않는다.
    public static void AlignCopyUpright(Animator animator)
    {
        Undo.RecordObject(animator.transform, "편집 모델 루트 정렬");
        Undo.RecordObjects(FindHumanBones(animator), "편집 모델 루트 정렬");
        Transform root = animator.transform;
        root.rotation = Quaternion.Euler(0f, root.eulerAngles.y, 0f);
        using var handler = new HumanPoseHandler(animator.avatar, root);
        var pose = new HumanPose();
        handler.GetHumanPose(ref pose);
        pose.bodyRotation = Quaternion.identity;
        handler.SetHumanPose(ref pose);
    }

    // 재컴파일하면 복사본 참조가 사라지므로 이름으로 다시 찾는다.
    public static Animator FindCopy(string objectName)
    {
        var copy = GameObject.Find(objectName);
        return copy == null ? null : copy.GetComponentInChildren<Animator>(true);
    }

    public static void DestroyCopy(string objectName)
    {
        var copy = GameObject.Find(objectName);
        if (copy != null)
        {
            Object.DestroyImmediate(copy);
        }
    }

    public static void ApplyClip(Animator animator, AnimationClip clip, float time, string undoName)
    {
        Undo.RecordObjects(FindHumanBones(animator), undoName);
        HumanPoseClipUtility.ApplyMuscles(animator, clip, time);
    }

    public static void SetMuscle(Animator animator, int muscleIndex, float value, string undoName)
    {
        Undo.RecordObjects(FindHumanBones(animator), undoName);
        using var handler = new HumanPoseHandler(animator.avatar, animator.transform);
        var pose = new HumanPose();
        handler.GetHumanPose(ref pose);
        pose.muscles[muscleIndex] = value;
        handler.SetHumanPose(ref pose);
    }

    // 한 손의 손가락 근육만 클립 값으로 바꾼다.
    public static void ApplyFingersFromClip(Animator animator, HandSide side, AnimationClip clip, float time, string undoName)
    {
        Undo.RecordObjects(FindHumanBones(animator), undoName);
        using var handler = new HumanPoseHandler(animator.avatar, animator.transform);
        var pose = new HumanPose();
        handler.GetHumanPose(ref pose);
        MuscleGroup group = side == HandSide.Left ? MuscleGroup.LeftFingers : MuscleGroup.RightFingers;
        for (int i = 0; i < pose.muscles.Length; i++)
        {
            string muscleName = HumanTrait.MuscleName[i];
            if (MuscleGroups.Classify(muscleName) == group)
            {
                pose.muscles[i] = HumanPoseClipUtility.Evaluate(clip, HumanPoseClipUtility.ToPropertyName(muscleName), time, pose.muscles[i]);
            }
        }

        handler.SetHumanPose(ref pose);
    }

    public static void SetElbowSwivel(Animator animator, HandSide side, float degrees, string undoName)
    {
        Undo.RecordObjects(FindHumanBones(animator), undoName);
        ArmPoseLibrary.SetElbowSwivel(animator, side, degrees);
    }

    public static void SetPullBack(Animator animator, HandSide side, Vector3 baselineLocal, float meters, string undoName)
    {
        Undo.RecordObjects(FindHumanBones(animator), undoName);
        ArmPoseLibrary.SetPullBack(animator, side, baselineLocal, meters);
    }

    public static void ApplyHandShape(Animator animator, HandSide side, HandShape shape, float curl, string undoName)
    {
        Undo.RecordObjects(HandPoseLibrary.FindFingerBones(animator, side).ToArray(), undoName);
        HandPoseLibrary.Apply(animator, side, shape, curl);
    }

    private static Object[] FindHumanBones(Animator animator)
    {
        var bones = new List<Object>();
        for (int i = 0; i < (int)HumanBodyBones.LastBone; i++)
        {
            Transform bone = animator.GetBoneTransform((HumanBodyBones)i);
            if (bone != null)
            {
                bones.Add(bone);
            }
        }

        return bones.ToArray();
    }
}
