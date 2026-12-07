using System;
using System.Collections.Generic;

/// <summary>
/// 상점. 진열 목록과 구매 흐름만 가진다.
/// 재화 차감, 인벤토리 추가는 아직 시스템이 없어서 ItemPurchased 이벤트로만 열어둠.
/// </summary>
public class ShopStage : InteractStage
{
    public event Action<ItemSO> ItemPurchased;

    protected readonly ShopStageSO data;
    private readonly List<ItemSO> remainingStock = new();

    public IReadOnlyList<ItemSO> RemainingStock => remainingStock;

    public ShopStage(ShopStageSO data)
    {
        this.data = data;
    }

    protected override void OnEnter()
    {
        remainingStock.Clear();
        remainingStock.AddRange(data.Stock);
    }

    public bool TryPurchase(ItemSO item)
    {
        if (!IsRunning || item == null) return false;
        if (!CanPurchase(item)) return false;
        if (!remainingStock.Remove(item)) return false;

        ItemPurchased?.Invoke(item);
        return true;
    }

    // 재화 확인 등은 기획 확정 후 여기서
    protected virtual bool CanPurchase(ItemSO item) => true;
}
