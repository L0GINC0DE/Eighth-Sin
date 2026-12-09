using UnityEngine;

/// <summary>
/// 스테이지가 씬에서 필요로 하는 참조 묶음. 필요한 게 늘어나면 여기에 추가.
/// </summary>
public class StageContext
{
    public TurnManager TurnManager { get; }
    public BattleUnit Player { get; }
    public Transform EnemyRoot { get; }
    public QuestLog QuestLog { get; }
    public Inventory Inventory { get; }
    public ErosionModule Erosion => Player != null ? Player.HealthCompo as ErosionModule : null;

    public StageContext(TurnManager turnManager, BattleUnit player, Transform enemyRoot, QuestLog questLog, Inventory inventory)
    {
        TurnManager = turnManager;
        Player = player;
        EnemyRoot = enemyRoot;
        QuestLog = questLog;
        Inventory = inventory;
    }
}
