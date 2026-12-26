using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>적 하나를 어느 줄에, 땅/공중 중 어디에 세울지.</summary>
[Serializable]
public struct EnemyPlacement
{
    public BattleUnit prefab;
    public BattlePosition position;
}

[CreateAssetMenu(menuName = "DLJ/Stage/Battle", fileName = "BattleStage")]
public class BattleStageSO : StageSO
{
    [SerializeField] private List<EnemyPlacement> enemies = new();

    public IReadOnlyList<EnemyPlacement> Enemies => enemies;

    public override Stage CreateStage() => new BattleStage(this);
}
