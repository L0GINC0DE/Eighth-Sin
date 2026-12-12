using System;
using UnityEngine;

/// <summary>
/// 플레이어 스킬 스택. 주사위 1개 = +1, 스킬 1회 = -1.
/// 플레이어 오브젝트에 붙어 있어서 스테이지가 바뀌어도 유지된다.
/// </summary>
[DisallowMultipleComponent]
public class SkillStack : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxStack = 3;

    /// <summary>(현재, 최대)</summary>
    public event Action<int, int> Changed;

    public int Max => maxStack;
    public int Current { get; private set; }
    public bool IsFull => Current >= maxStack;
    public bool CanConsume => Current > 0;

    public bool TryAdd(int amount = 1)
    {
        if (amount <= 0 || IsFull) return false;
        SetCurrent(Current + amount);
        return true;
    }

    public bool TryConsume()
    {
        if (!CanConsume) return false;
        SetCurrent(Current - 1);
        return true;
    }

    public void SetMax(int value)
    {
        maxStack = Mathf.Max(1, value);
        SetCurrent(Current, force: true);
    }

    public void Clear() => SetCurrent(0);

    private void SetCurrent(int value, bool force = false)
    {
        value = Mathf.Clamp(value, 0, maxStack);
        if (!force && Current == value) return;

        Current = value;
        Changed?.Invoke(Current, maxStack);
    }
}
