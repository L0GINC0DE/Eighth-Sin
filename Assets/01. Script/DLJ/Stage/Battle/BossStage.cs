/// <summary>
/// 보스 전투. 지금은 일반 전투와 동일. 페이즈/연출은 기획 확정 후 override 로 확장.
/// </summary>
public class BossStage : BattleStage
{
    protected readonly BossStageSO bossData;

    public BossStage(BossStageSO data) : base(data)
    {
        bossData = data;
    }
}
