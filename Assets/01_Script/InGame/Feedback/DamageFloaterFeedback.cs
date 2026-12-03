using Lean.Pool;
using UnityEngine;

// 피격 위치에 랜덤한 오프셋을 더해 대미지 숫자 연출을 생성한다.
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [Header("참조")]
    [SerializeField] private DamageFloater _floaterPrefab;

    [Header("오프셋")]
    [SerializeField] private Vector2 _offsetRange = new Vector2(0.3f, 0.2f);

    private void Awake()
    {
        if (_floaterPrefab == null)
        {
            Debug.LogError("DamageFloater 프리팹이 연결되지 않았습니다.", this);
        }
    }

    public void Play(ClickInfo clickInfo)
    {
        if (_floaterPrefab == null)
        {
            Debug.LogError("DamageFloater 프리팹이 연결되지 않아 대미지 숫자를 띄울 수 없습니다.", this);
            return;
        }

        var randomOffset = new Vector2(
            Random.Range(-_offsetRange.x, _offsetRange.x),
            Random.Range(-_offsetRange.y, _offsetRange.y));

        Vector2 spawnPosition = clickInfo.HitPosition + randomOffset;
        DamageFloater floater = LeanPool.Spawn(_floaterPrefab, spawnPosition, Quaternion.identity);
        if (floater == null)
        {
            return;
        }
        var offsetClickInfo = new ClickInfo(clickInfo.Damage, spawnPosition, clickInfo.ClickType);
        floater.Show(offsetClickInfo);
    }
}
