using UnityEngine;

[CreateAssetMenu(menuName = "DLJ/Skill/Defense", fileName = "DefenseSkill")]
public class DefenseSkillSO : SkillSO
{
    [SerializeField, Min(1)] private int guard = 10;

    public override SkillTarget Target => SkillTarget.Self;

    public override bool Execute(BattleUnit caster, BattleUnit target)
    {
        if (caster == null || !caster.TryGetComponent(out GuardModule guardModule))
        {
            Debug.LogWarning("방어 스킬: 시전자에 GuardModule 이 없음", caster);
            return false;
        }

        guardModule.AddGuard(guard);
        return true;
    }
}
