using System;
using System.Collections.Generic;

/// <summary>
/// 이번 판에서 가진 아이템 목록. 칸 하나에 아이템 하나라서 같은 아이템이 여러 개면 여러 칸을 차지한다.
/// 동전도 일반 아이템과 똑같이 여기에 들어간다. 스테이지 사이에서 유지되고, StageManager가 들고 있다.
/// </summary>
public class Inventory
{
    public event Action Changed;

    private readonly List<ItemSO> items = new();

    public IReadOnlyList<ItemSO> Items => items;

    // 같은 아이템이 몇 칸 있는지 (동전 결제 확인용)
    public int GetCount(ItemSO item)
    {
        if (item == null) return 0;

        int count = 0;
        foreach (ItemSO owned in items)
            if (owned == item) count++;
        return count;
    }

    public bool Has(ItemSO item, int amount = 1) => GetCount(item) >= amount;

    public void Add(ItemSO item, int amount = 1)
    {
        if (item == null || amount <= 0) return;

        for (int i = 0; i < amount; i++)
            items.Add(item);
        Changed?.Invoke();
    }

    public bool TryRemove(ItemSO item, int amount = 1)
    {
        if (amount <= 0 || !Has(item, amount)) return false;

        for (int i = 0; i < amount; i++)
            items.Remove(item);
        Changed?.Invoke();
        return true;
    }

    public void Clear()
    {
        items.Clear();
        Changed?.Invoke();
    }
}
