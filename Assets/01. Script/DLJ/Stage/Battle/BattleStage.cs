using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 일반 전투. 적을 생성하고 기존 TurnManager 에 전투를 맡긴 뒤, 종료 상태만 받아서 결과를 낸다.
/// </summary>
public class BattleStage : Stage
{
    protected readonly BattleStageSO data;
    protected readonly List<BattleUnit> spawnedEnemies = new();

    public BattleStage(BattleStageSO data)
    {
        this.data = data;
    }

    protected override void OnEnter()
    {
        SpawnEnemies();

        Context.TurnManager.BattleStateChanged += HandleBattleStateChanged;
        Context.TurnManager.AddTurn(spawnedEnemies);
        Context.TurnManager.StartTurn();
    }

    protected override void OnExit()
    {
        Context.TurnManager.BattleStateChanged -= HandleBattleStateChanged;
        DespawnEnemies();
    }

    protected virtual void SpawnEnemies()
    {
        foreach (var prefab in data.EnemyPrefabs)
        {
            if (prefab == null) continue;
            spawnedEnemies.Add(Object.Instantiate(prefab, Context.EnemyRoot));
        }
    }

    protected virtual void DespawnEnemies()
    {
        foreach (var enemy in spawnedEnemies)
        {
            if (enemy != null) Object.Destroy(enemy.gameObject);
        }
        spawnedEnemies.Clear();
    }

    private void HandleBattleStateChanged(TurnManager.BattleState state)
    {
        if (state != TurnManager.BattleState.Ended) return;

        bool playerAlive = Context.Player != null && Context.Player.IsAlive;
        Finish(playerAlive ? StageResult.Clear : StageResult.Fail);
    }
}
