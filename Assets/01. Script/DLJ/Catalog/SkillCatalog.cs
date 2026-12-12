using UnityEngine;

[CreateAssetMenu(menuName = "DLJ/Catalog/Skill", fileName = "SkillCatalog")]
public sealed class SkillCatalog : SOCatalog<SkillSO>
{
    protected override string GetId(SkillSO entry) => entry.Id;
}
