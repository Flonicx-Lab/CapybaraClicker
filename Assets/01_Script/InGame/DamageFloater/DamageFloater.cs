using DG.Tweening;
using Lean.Pool;
using TMPro;
using UnityEngine;

// 피격 위치에 대미지 숫자를 띄우고 애니메이션 후 제거한다.
public class DamageFloater : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private TextMeshPro _damageText;

    [Header("연출 시간")]
    [SerializeField] private float _popDuration = 0.2f;
    [SerializeField] private float _moveDuration = 0.8f;
    [SerializeField] private float _fadeDelay = 0.4f;
    [SerializeField] private float _fadeDuration = 0.4f;

    [Header("연출 수치")]
    [SerializeField] private float _startScaleRatio = 0.3f;
    [SerializeField] private float _moveHeight = 1f;
    [SerializeField] private float _manualScale = 1f;
    [SerializeField] private float _autoScale = 0.85f;
    [SerializeField] private Color _manualColor = Color.white;
    [SerializeField] private Color _autoColor = new Color(0.53f, 0.81f, 0.98f, 1f);

    private Sequence _sequence;

    private void OnDisable()
    {
        _sequence?.Kill();
    }

    private void OnDestroy()
    {
        _sequence?.Kill();
    }

    public void Show(ClickInfo clickInfo)
    {
        if (_damageText == null)
        {
            Debug.LogError("DamageText가 연결되지 않았습니다.", this);
            return;
        }

        bool isManual = clickInfo.ClickType == ClickType.Manual;
        Color targetColor = isManual ? _manualColor : _autoColor;
        float targetScale = isManual ? _manualScale : _autoScale;

        transform.position = clickInfo.HitPosition;
        transform.localScale = Vector3.one * (targetScale * _startScaleRatio);

        _damageText.text = "+" + clickInfo.Damage.ToFormattedString();
        _damageText.color = targetColor;
        _damageText.alpha = 1f;

        Tween fadeTween = DOTween.To(
            () => _damageText.alpha,
            alpha => _damageText.alpha = alpha,
            0f,
            _fadeDuration);

        _sequence?.Kill();
        _sequence = DOTween.Sequence();
        _sequence.Append(transform.DOScale(targetScale, _popDuration).SetEase(Ease.OutBack));
        _sequence.Join(transform.DOMoveY(transform.position.y + _moveHeight, _moveDuration));
        _sequence.Insert(_fadeDelay, fadeTween);
        _sequence.OnComplete(() => LeanPool.Despawn(this));
    }
}
