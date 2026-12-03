using UnityEngine;

// 자식 오브젝트의 피드백들을 수집하고 일괄 실행한다.
public class FeedbackContainer : MonoBehaviour
{
    private IFeedback[] _feedbacks;

    private void Awake()
    {
        _feedbacks = GetComponentsInChildren<IFeedback>();
    }

    public void PlayAll(ClickInfo clickInfo)
    {
        if (_feedbacks == null)
        {
            return;
        }

        foreach (IFeedback feedback in _feedbacks)
        {
            feedback.Play(clickInfo);
        }
    }
}
