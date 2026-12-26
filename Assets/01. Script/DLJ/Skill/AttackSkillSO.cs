using UnityEngine;

[CreateAssetMenu(menuName = "DLJ/Skill/Attack", fileName = "AttackSkill")]
public class AttackSkillSO : SkillSO
{
    [SerializeField, Min(1)] private int damage = 15;
    [SerializeField, Min(1)] private int range = 2;

    public override SkillTarget Target => SkillTarget.Enemy;
    public override int Range => range;

    public override bool Execute(BattleUnit caster, BattleUnit target)
    {
        if (target == null || !target.IsAlive) return false;

        target.HealthCompo.TakeDamage(damage);
        return true;
    }
}
