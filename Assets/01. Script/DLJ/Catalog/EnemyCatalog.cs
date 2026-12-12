using UnityEngine;

[CreateAssetMenu(menuName = "DLJ/Catalog/Enemy", fileName = "EnemyCatalog")]
public sealed class EnemyCatalog : SOCatalog<EnemySO>
{
    protected override string GetId(EnemySO entry) => entry.Id;
}
