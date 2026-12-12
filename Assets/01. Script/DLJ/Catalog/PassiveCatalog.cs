using UnityEngine;

[CreateAssetMenu(menuName = "DLJ/Catalog/Passive", fileName = "PassiveCatalog")]
public sealed class PassiveCatalog : SOCatalog<PassiveSO>
{
    protected override string GetId(PassiveSO entry) => entry.Id;
}
