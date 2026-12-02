// 근육 이름을 채널 규칙을 거는 근육 묶음으로 나눈다.
public static class MuscleGroups
{
    public static MuscleGroup Classify(string muscleName)
    {
        bool isLeft = muscleName.StartsWith("Left ");
        if (HumanPoseClipUtility.IsFingerMuscle(muscleName))
        {
            return isLeft ? MuscleGroup.LeftFingers : MuscleGroup.RightFingers;
        }

        if (muscleName.Contains("Forearm Twist") || muscleName.Contains(" Hand "))
        {
            return isLeft ? MuscleGroup.LeftWrist : MuscleGroup.RightWrist;
        }

        if (muscleName.Contains("Shoulder") || muscleName.Contains(" Arm ") || muscleName.Contains("Forearm"))
        {
            return isLeft ? MuscleGroup.LeftArm : MuscleGroup.RightArm;
        }

        if (muscleName.Contains("Leg") || muscleName.Contains("Foot") || muscleName.Contains("Toes"))
        {
            return MuscleGroup.Legs;
        }

        if (muscleName.StartsWith("Neck") || muscleName.StartsWith("Head") || muscleName.Contains("Eye") || muscleName.StartsWith("Jaw"))
        {
            return MuscleGroup.Head;
        }

        return MuscleGroup.Body;
    }
}
