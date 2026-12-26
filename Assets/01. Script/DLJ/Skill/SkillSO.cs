using UnityEngine;

public enum SkillTarget { Enemy, Self }

/// <summary>
/// 모든 스킬의 베이스. 스택 1개 = 1회 발동이라 비용 필드는 없음.
/// 효과는 상속해서 Execute 만 구현하면 된다. 표시 정보는 아이템이랑 같은 IItem 으로 노출.
/// </summary>
public abstract class SkillSO : ScriptableObject, IItem
{
    [SerializeField] private string id = string.Empty;
    [SerializeField] private string displayName = string.Empty;
    [SerializeField, TextArea] private string description = string.Empty;
    [SerializeField] private Sprite icon = null;

    public string Id => id;
    public string DisplayName => displayName;
    public string Description => description;
    public Sprite Icon => icon;

    public abstract SkillTarget Target { get; }

    /// <summary>공격 사거리. 적을 대상으로 하는 스킬에만 의미가 있다.</summary>
    public virtual int Range => 1;

    /// <summary>실제 효과. 실패하면 false 를 돌려주고, 그때는 스택이 소모되지 않는다.</summary>
    public abstract bool Execute(BattleUnit caster, BattleUnit target);
}
