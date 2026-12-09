using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 상점 결제 방식. 여러 개를 같이 고를 수 있고, 구매할 때 그중 하나로 낸다.
/// AddErosion: 침식도가 가격만큼 오른다 (100%에 닿는 구매는 불가)
/// SpendErosion: 쌓인 침식도를 가격만큼 소모한다 (침식도가 모자라면 불가)
/// Item: 지정한 아이템(동전 등)을 가격 개수만큼 소모한다
/// </summary>
[Flags]
public enum ShopPayment
{
    None = 0,
    AddErosion = 1 << 0,
    SpendErosion = 1 << 1,
    Item = 1 << 2,
}

[Serializable]
public class ShopEntry
{
    [SerializeField] private ItemSO item;
    [Tooltip("결제 방식마다 가격이 다르다. 상점에서 켜둔 방식만 쓰임")]
    [SerializeField, Min(0)] private int addErosionPrice;
    [SerializeField, Min(0)] private int spendErosionPrice;
    [SerializeField, Min(0)] private int itemPrice;

    public ItemSO Item => item;

    public int GetPrice(ShopPayment payment) => payment switch
    {
        ShopPayment.AddErosion => addErosionPrice,
        ShopPayment.SpendErosion => spendErosionPrice,
        ShopPayment.Item => itemPrice,
        _ => 0
    };
}

[CreateAssetMenu(menuName = "DLJ/Stage/Shop", fileName = "ShopStage")]
public class ShopStageSO : StageSO
{
    [SerializeField] private ShopPayment payments = ShopPayment.AddErosion;
    [Tooltip("payments 에 Item 이 있을 때 소모할 재화 아이템 (동전)")]
    [SerializeField] private ItemSO currencyItem;
    [SerializeField] private List<ShopEntry> stock = new();

    public ShopPayment Payments => payments;
    public ItemSO CurrencyItem => currencyItem;
    public IReadOnlyList<ShopEntry> Stock => stock;

    // payment 는 방식 하나만 넣어야 함
    public bool Accepts(ShopPayment payment)
        => payment != ShopPayment.None && (payment & (payment - 1)) == 0 && payments.HasFlag(payment);

    public override Stage CreateStage() => new ShopStage(this);
}
