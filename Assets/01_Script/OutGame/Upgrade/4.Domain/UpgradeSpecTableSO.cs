using System.Collections.Generic;
using UnityEngine;

// 업그레이드 기획 값 목록을 보관하는 스크립터블 오브젝트다.
public class UpgradeSpecTableSO : ScriptableObject
{
    [SerializeField] private List<UpgradeSpec> _specs = new();

    public IReadOnlyList<UpgradeSpec> Specs => _specs;
}
