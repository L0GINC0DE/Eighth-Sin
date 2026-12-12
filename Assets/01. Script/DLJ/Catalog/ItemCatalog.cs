using UnityEngine;

[CreateAssetMenu(menuName = "DLJ/Catalog/Item", fileName = "ItemCatalog")]
public sealed class ItemCatalog : SOCatalog<ItemSO>
{
    protected override string GetId(ItemSO entry) => entry.Id;
}
