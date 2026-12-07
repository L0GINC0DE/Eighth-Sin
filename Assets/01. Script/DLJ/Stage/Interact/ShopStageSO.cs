using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "DLJ/Stage/Shop", fileName = "ShopStage")]
public class ShopStageSO : StageSO
{
    // 가격, 재화, 무작위 진열 여부는 기획 확정 후 추가
    [SerializeField] private List<ItemSO> stock = new();

    public IReadOnlyList<ItemSO> Stock => stock;

    public override Stage CreateStage() => new ShopStage(this);
}
