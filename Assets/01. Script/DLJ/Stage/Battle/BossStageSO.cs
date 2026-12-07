using UnityEngine;

[CreateAssetMenu(menuName = "DLJ/Stage/Boss", fileName = "BossStage")]
public class BossStageSO : BattleStageSO
{
    // 보스 전용 데이터(페이즈, 연출 등)는 기획 확정 후 추가

    public override Stage CreateStage() => new BossStage(this);
}
