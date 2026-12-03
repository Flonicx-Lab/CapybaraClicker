using UnityEngine;

// 피격 위치에 입자 이펙트를 방출한다.
[RequireComponent(typeof(ParticleSystem))]
public class HitEffectFeedback : MonoBehaviour, IFeedback
{
    [Header("방출 개수")]
    [SerializeField] private int _manualEmitCount = 6;
    [SerializeField] private int _autoEmitCount = 2;

    [Header("색상")]
    [SerializeField] private Color _manualColor = new Color(1f, 0.96f, 0.82f, 0.95f);
    [SerializeField] private Color _autoColor = new Color(0.65f, 0.88f, 1f, 0.75f);

    [Header("속도와 가속도")]
    [SerializeField] private float _minSpeed = 1.4f;
    [SerializeField] private float _maxSpeed = 2.8f;
    [SerializeField] private float _minSize = 0.12f;
    [SerializeField] private float _maxSize = 0.24f;
    [SerializeField] private float _lifetime = 0.28f;
    [SerializeField] private float _gravityScale = 1.2f;
    [SerializeField] private float _damping = 0.18f;

    private ParticleSystem _particleSystem;

    private void Awake()
    {
        _particleSystem = GetComponent<ParticleSystem>();
        ConfigureParticleSystem();
    }

    public void Play(ClickInfo clickInfo)
    {
        if (_particleSystem == null)
        {
            Debug.LogError("ParticleSystem이 없어 타격 이펙트를 재생할 수 없습니다.", this);
            return;
        }

        bool isManual = clickInfo.ClickType == ClickType.Manual;
        int emitCount = isManual ? _manualEmitCount : _autoEmitCount;
        Color emitColor = isManual ? _manualColor : _autoColor;

        EmitBurst(clickInfo.HitPosition, emitCount, emitColor);
    }

    private void ConfigureParticleSystem()
    {
        ParticleSystem.MainModule main = _particleSystem.main;
        main.playOnAwake = false;
        main.loop = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.stopAction = ParticleSystemStopAction.None;
        main.gravityModifier = _gravityScale;
        main.maxParticles = 200;

        ParticleSystem.EmissionModule emission = _particleSystem.emission;
        emission.enabled = false;

        ParticleSystem.LimitVelocityOverLifetimeModule limitVelocity = _particleSystem.limitVelocityOverLifetime;
        limitVelocity.enabled = true;
        limitVelocity.limit = 0.2f;
        limitVelocity.dampen = _damping;

        ConfigureFadeAndShrink();
    }

    private void ConfigureFadeAndShrink()
    {
        ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = _particleSystem.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        var shrinkCurve = new AnimationCurve(
            new Keyframe(0f, 1f),
            new Keyframe(0.4f, 0.85f),
            new Keyframe(1f, 0f));
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, shrinkCurve);

        ParticleSystem.ColorOverLifetimeModule colorOverLifetime = _particleSystem.colorOverLifetime;
        colorOverLifetime.enabled = true;
        var fadeGradient = new Gradient();
        fadeGradient.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.85f, 0.55f), new GradientAlphaKey(0f, 1f) });
        colorOverLifetime.color = fadeGradient;
    }

    private void EmitBurst(Vector2 hitPosition, int emitCount, Color emitColor)
    {
        var emitParams = new ParticleSystem.EmitParams();
        emitParams.position = hitPosition;
        emitParams.startColor = emitColor;
        emitParams.startLifetime = _lifetime;

        for (int i = 0; i < emitCount; i++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float speed = Random.Range(_minSpeed, _maxSpeed);
            var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

            emitParams.velocity = direction * speed;
            emitParams.startSize = Random.Range(_minSize, _maxSize);
            _particleSystem.Emit(emitParams, 1);
        }
    }
}
