using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 적 한 종류의 데이터. 체력/공격력/패시브/스킬/드랍 아이템만 들고 있다.
/// </summary>
[CreateAssetMenu(menuName = "DLJ/Enemy", fileName = "Enemy")]
public sealed class EnemySO : ScriptableObject
{
    [Serializable]
    public struct DropEntry
    {
        public ItemSO item;
        [Range(0f, 1f)] public float chance;
    }

    [SerializeField] private string id = string.Empty;
    [SerializeField] private string displayName = string.Empty;

    [Header("Stat")]
    [SerializeField, Min(1)] private int maxHealth = 10;
    [SerializeField, Min(0)] private int attack = 1;

    [Header("Ability")]
    [SerializeField] private List<PassiveSO> passives = new();
    [SerializeField] private List<SkillSO> skills = new();

    [Header("Drop")]
    [SerializeField] private List<DropEntry> drops = new();

    public string Id => id;
    public string DisplayName => displayName;
    public int MaxHealth => maxHealth;
    public int Attack => attack;
    public IReadOnlyList<PassiveSO> Passives => passives;
    public IReadOnlyList<SkillSO> Skills => skills;
    public IReadOnlyList<DropEntry> Drops => drops;
}
