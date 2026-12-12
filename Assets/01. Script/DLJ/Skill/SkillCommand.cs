/// <summary>
/// AttackCommand 와 같은 방식. 스택 확인 → 스킬 실행 → 성공했을 때만 스택 1 소모.
/// </summary>
public class SkillCommand : ICommand
{
    private readonly BattleUnit caster;
    private readonly BattleUnit target;
    private readonly SkillSO skill;
    private readonly SkillStack stack;

    public SkillCommand(BattleUnit caster, BattleUnit target, SkillSO skill, SkillStack stack)
    {
        this.caster = caster;
        this.target = target;
        this.skill = skill;
        this.stack = stack;
    }

    public bool Execute()
    {
        if (caster == null || !caster.IsAlive) return false;
        if (skill == null || stack == null || !stack.CanConsume) return false;

        BattleUnit finalTarget = skill.Target == SkillTarget.Self ? caster : target;
        if (!skill.Execute(caster, finalTarget)) return false;

        return stack.TryConsume();
    }
}
