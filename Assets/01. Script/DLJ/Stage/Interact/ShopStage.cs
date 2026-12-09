using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 상점. 진열 목록과 구매 흐름을 가진다.
/// 결제 방식은 ShopStageSO.Payments 에서 켜둔 것 중 하나를 골라서 내고, 산 아이템은 인벤토리로 들어간다.
/// </summary>
public class ShopStage : InteractStage
{
    public event Action<ItemSO> ItemPurchased;

    protected readonly ShopStageSO data;
    private readonly List<ShopEntry> remainingStock = new();

    public ShopPayment Payments => data.Payments;
    public IReadOnlyList<ShopEntry> RemainingStock => remainingStock;

    public ShopStage(ShopStageSO data)
    {
        this.data = data;
    }

    protected override void OnEnter()
    {
        remainingStock.Clear();
        remainingStock.AddRange(data.Stock);
    }

    public bool TryPurchase(ShopEntry entry, ShopPayment payment)
    {
        if (!IsRunning || entry == null || entry.Item == null) return false;
        if (!remainingStock.Contains(entry)) return false;
        if (!CanPurchase(entry, payment) || !Pay(payment, entry.GetPrice(payment))) return false;

        remainingStock.Remove(entry);
        Context.Inventory.Add(entry.Item);
        ItemPurchased?.Invoke(entry.Item);
        return true;
    }

    // UI 에서 결제 버튼별 활성화 여부 판단에도 씀
    public virtual bool CanPurchase(ShopEntry entry, ShopPayment payment)
    {
        if (entry == null || !data.Accepts(payment)) return false;

        int price = entry.GetPrice(payment);
        return payment switch
        {
            ShopPayment.AddErosion => GetErosion()?.CanAddErosion(price) ?? false,
            ShopPayment.SpendErosion => GetErosion()?.CanSpendErosion(price) ?? false,
            ShopPayment.Item => data.CurrencyItem != null && Context.Inventory.Has(data.CurrencyItem, price),
            _ => false
        };
    }

    protected virtual bool Pay(ShopPayment payment, int price)
    {
        return payment switch
        {
            ShopPayment.AddErosion => GetErosion()?.TryAddErosion(price) ?? false,
            ShopPayment.SpendErosion => GetErosion()?.TrySpendErosion(price) ?? false,
            ShopPayment.Item => price == 0 || Context.Inventory.TryRemove(data.CurrencyItem, price),
            _ => false
        };
    }

    private ErosionModule GetErosion()
    {
        ErosionModule erosion = Context.Erosion;
        if (erosion == null)
            Debug.LogWarning("플레이어에 ErosionModule 이 없음. 침식도 결제 불가");
        return erosion;
    }
}
