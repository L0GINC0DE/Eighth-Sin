using System.Collections.Generic;
using UnityEngine;

/// <summary>플레이어가 장착한 스킬 목록. 지금은 인스펙터에서 직접 넣는다.</summary>
[DisallowMultipleComponent]
public class SkillLoadout : MonoBehaviour
{
    [SerializeField] private List<SkillSO> skills = new();

    public IReadOnlyList<SkillSO> Skills => skills;

    public SkillSO Get(int index)
        => index >= 0 && index < skills.Count ? skills[index] : null;
}
