using System;
using UnityEngine;

/// <summary>
/// 방어도. HealthModule 이 피해를 받기 전에 여기서 먼저 깎는다.
/// 플레이어 턴이 다시 시작되면 TurnManager 가 Clear 한다.
/// </summary>
[DisallowMultipleComponent]
public class GuardModule : MonoBehaviour
{
    public event Action<int> GuardChanged;

    public int Guard { get; private set; }

    public void AddGuard(int amount)
    {
        if (amount <= 0) return;
        SetGuard(Guard + amount);
    }

    /// <summary>방어도로 막고 남은 피해량을 돌려준다.</summary>
    public int Absorb(int damage)
    {
        if (damage <= 0 || Guard <= 0) return damage;

        int blocked = Mathf.Min(Guard, damage);
        SetGuard(Guard - blocked);
        return damage - blocked;
    }

    public void Clear() => SetGuard(0);

    private void SetGuard(int value)
    {
        value = Mathf.Max(0, value);
        if (Guard == value) return;

        Guard = value;
        GuardChanged?.Invoke(Guard);
    }
}
