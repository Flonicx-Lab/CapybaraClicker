using DG.Tweening;
using UnityEngine;

// 피격 시 메인 카메라를 흔드는 연출을 재생한다.
public class CameraFeedback : MonoBehaviour, IFeedback
{
    [Header("카메라 흔들기")]
    [SerializeField] private float _shakeDuration = 0.1f;
    [SerializeField] private float _shakeStrength = 0.08f;
    [SerializeField] private int _shakeVibrato = 10;
    [SerializeField] private float _shakeRandomness = 90f;

    private Transform _cameraTransform;
    private Vector3 _originalPosition;

    private void Awake()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("메인 카메라가 없어 CameraFeedback을 초기화할 수 없습니다.", this);
            return;
        }

        _cameraTransform = mainCamera.transform;
        _originalPosition = _cameraTransform.localPosition;
    }

    public void Play(ClickInfo clickInfo)
    {
        if (_cameraTransform == null)
        {
            Debug.LogError("카메라 Transform이 연결되지 않아 흔들기를 재생할 수 없습니다.", this);
            return;
        }

        _cameraTransform.DOKill();
        _cameraTransform.localPosition = _originalPosition;
        _cameraTransform.DOShakePosition(_shakeDuration, _shakeStrength, _shakeVibrato, _shakeRandomness);
    }
}
