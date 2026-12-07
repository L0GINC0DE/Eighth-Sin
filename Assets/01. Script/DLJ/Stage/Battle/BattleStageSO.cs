using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "DLJ/Stage/Battle", fileName = "BattleStage")]
public class BattleStageSO : StageSO
{
    [SerializeField] private List<BattleUnit> enemyPrefabs = new();

    public IReadOnlyList<BattleUnit> EnemyPrefabs => enemyPrefabs;

    public override Stage CreateStage() => new BattleStage(this);
}
