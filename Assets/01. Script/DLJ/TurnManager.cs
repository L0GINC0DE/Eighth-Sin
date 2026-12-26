using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnManager : MonoSingleton<TurnManager>
{
    public enum BattleState { Ready, PlayerTurn, EnemyTurn, Ended }
    
    [SerializeField] private BattleUnit player;
    [SerializeField] private float turnDelay = 0.8f;

    private readonly List<BattleUnit> enemies = new();
    private bool isProcessing;
    private bool stackedThisTurn;
    private SkillStack playerSkillStack;
    private SkillLoadout playerSkillLoadout;

    public event Action<BattleState> BattleStateChanged;
    /// <summary>플레이어가 고른 대상이 바뀜. 해제되면 null.</summary>
    public event Action<BattleUnit> TargetChanged;

    public BattleState State { get; private set; }
    public BattleUnit CurrentUnit { get; private set; }
    public BattleUnit SelectedTarget { get; private set; }
    public IReadOnlyList<BattleUnit> Enemies => enemies;
    public bool BattleEnded { get; private set; }
    public bool IsPlayerTurn => CurrentUnit != null && CurrentUnit == player;
    public bool CanBasicAttack => IsPlayerTurn && !isProcessing && !stackedThisTurn;
    public SkillStack PlayerSkillStack
    {
        get
        {
            if (playerSkillStack == null && player != null) player.TryGetComponent(out playerSkillStack);
            return playerSkillStack;
        }
    }
    public SkillLoadout PlayerSkillLoadout
    {
        get
        {
            if (playerSkillLoadout == null && player != null) player.TryGetComponent(out playerSkillLoadout);
            return playerSkillLoadout;
        }
    }

    private void LateUpdate()
    {
        if (CurrentUnit != null && !isProcessing) CheckBattleEnd();
    }

    public void AddTurn(IEnumerable<BattleUnit> units)
    {
        if (isProcessing) return;

        CurrentUnit = null;
        SelectTarget(null);
        enemies.Clear();
        BattleEnded = false;

        if (units != null) enemies.AddRange(units);
        SetBattleState(BattleState.Ready);
    }

    public void StartTurn()
    {
        if (!isActiveAndEnabled || isProcessing) return;
        if (CurrentUnit != null || BattleEnded) return;
        if (player == null) return;
        BeginPlayerTurn();
    }

    /// <summary>버튼 연결용. 고른 적을, 없으면 닿는 적 중 가장 가까운 적을 공격.</summary>
    public void AttackFirstEnemy()
    {
        PlayerAttack(ResolveTarget(player.AttackCompo.Range));
    }

    /// <summary>공격 대상을 고른다. null 이면 해제.</summary>
    public void SelectTarget(BattleUnit target)
    {
        if (target != null && (!enemies.Contains(target) || !IsAlive(target))) return;
        if (SelectedTarget == target) return;

        SelectedTarget = target;
        TargetChanged?.Invoke(target);
    }

    /// <summary>지금 target 을 공격하는 데 필요한 사거리. 살아 있는 적 배치에 따라 매번 달라진다.</summary>
    public int GetRequiredRange(BattleUnit target)
        => BattlePosition.GetRequiredRange(target.Position, enemies.FindAll(IsAlive).ConvertAll(enemy => enemy.Position));

    private bool IsInRange(BattleUnit target, int range)
    {
        int required = GetRequiredRange(target);
        if (required <= range) return true;

        Debug.Log($"사거리 부족: [{target.name}] 필요 {required}, 현재 {range}", target);
        return false;
    }

    // 고른 적이 있으면 안 닿아도 그 적을 돌려준다. 멋대로 다른 적을 때리면 안 되니까
    private BattleUnit ResolveTarget(int range)
    {
        if (IsAlive(SelectedTarget)) return SelectedTarget;

        BattleUnit nearest = null;
        int nearestRange = int.MaxValue;
        foreach (BattleUnit enemy in enemies)
        {
            if (!IsAlive(enemy)) continue;

            int required = GetRequiredRange(enemy);
            if (required > range || required >= nearestRange) continue;
            nearest = enemy;
            nearestRange = required;
        }

        if (nearest == null) Debug.Log($"사거리 {range} 로 닿는 적이 없음", this);
        return nearest;
    }

    public bool PlayerAttack(BattleUnit target)
    {
        if (!isActiveAndEnabled || isProcessing) return false;
        if (!CanBasicAttack) return false;
        if (target == null || !enemies.Contains(target) || !IsAlive(target)) return false;
        if (!IsInRange(target, player.AttackCompo.Range)) return false;

        if (!new AttackCommand(player, target).Execute())
            return false;

        Debug.Log($"플레이어가 적 [{target.name}]을 공격", target);
        EndTurn();
        return true;
    }

    /// <summary>주사위 1개를 스택으로 바꾼다. 이번 턴에 한 번이라도 쌓으면 기본 공격은 막힌다.</summary>
    public bool TryStackDie()
    {
        if (!isActiveAndEnabled || isProcessing || !IsPlayerTurn) return false;
        if (PlayerSkillStack == null)
        {
            Debug.LogWarning("플레이어에 SkillStack 이 없음", player);
            return false;
        }
        if (!PlayerSkillStack.TryAdd()) return false;

        stackedThisTurn = true;
        return true;
    }

    /// <summary>스택 1개로 스킬 1회. 턴은 끝나지 않는다.</summary>
    public bool PlayerUseSkill(SkillSO skill, BattleUnit target)
    {
        if (!isActiveAndEnabled || isProcessing || !IsPlayerTurn || skill == null) return false;
        if (skill.Target == SkillTarget.Enemy)
        {
            if (target == null || !enemies.Contains(target) || !IsAlive(target)) return false;
            if (!IsInRange(target, skill.Range)) return false;
        }

        if (!new SkillCommand(player, target, skill, PlayerSkillStack).Execute())
            return false;

        Debug.Log($"플레이어 스킬 [{skill.DisplayName}] 사용", player);
        return true;
    }

    /// <summary>버튼 연결용. 장착 슬롯 index 의 스킬을 고른 적(없으면 닿는 적 중 가장 가까운 적)에게 사용.</summary>
    public void UseSkillOnFirstEnemy(int slot)
    {
        if (PlayerSkillLoadout == null) return;

        SkillSO skill = PlayerSkillLoadout.Get(slot);
        if (skill == null) return;
        PlayerUseSkill(skill, skill.Target == SkillTarget.Enemy ? ResolveTarget(skill.Range) : null);
    }

    public void EndTurn()
    {
        if (!isActiveAndEnabled || isProcessing) return;
        if (!IsPlayerTurn) return;

        isProcessing = true;
        SetBattleState(BattleState.EnemyTurn);
        StartCoroutine(EnemyRoutine());
    }

    private void BeginPlayerTurn()
    {
        if (CheckBattleEnd()) return;
        stackedThisTurn = false;
        if (player.TryGetComponent(out GuardModule guard)) guard.Clear();
        CurrentUnit = player;
        SetBattleState(BattleState.PlayerTurn);
        Debug.Log("플레이어 턴", player);
    }

    private bool CheckBattleEnd()
    {
        if (BattleEnded) return true;
        if (IsAlive(player) && GetFirstLivingEnemy() != null) return false;

        BattleEnded = true;
        CurrentUnit = null;
        // 적 턴 도중에 끝나도 바로 다음 전투를 받을 수 있어야 한다
        isProcessing = false;
        SetBattleState(BattleState.Ended);
        Debug.Log(IsAlive(player) ? "승리" : "패배", this);
        return true;
    }

    private void SetBattleState(BattleState nextState)
    {
        if (State == nextState) return;

        State = nextState;
        BattleStateChanged?.Invoke(State);
    }

    public BattleUnit GetFirstLivingEnemy() => enemies.Find(IsAlive);

    

    private IEnumerator EnemyRoutine()
    {
        foreach (var enemy in enemies)
        {
            if (CheckBattleEnd()) yield break;
            if (!IsAlive(enemy)) continue;

            EnemyTurn(enemy);
            yield return new WaitForSeconds(turnDelay);

            if (CheckBattleEnd()) yield break;
            if (!IsAlive(enemy)) continue;

            new AttackCommand(enemy, player).Execute();
            Debug.Log($"적 공격");
        }

        isProcessing = false;
        BeginPlayerTurn();
    }

    private void EnemyTurn(BattleUnit enemy)
    {
        CurrentUnit = enemy;
        Debug.Log($"적 턴: {CurrentUnit.name}", enemy);
    }


    private static bool IsAlive(BattleUnit unit) => unit != null && unit.IsAlive;
}
