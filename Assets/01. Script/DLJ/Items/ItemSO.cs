using UnityEngine;

[CreateAssetMenu(menuName = "DLJ/Item", fileName = "Item")]
public sealed class ItemSO : ScriptableObject, IItem
{
    [SerializeField] private string id = string.Empty;
    [SerializeField] private string displayName = string.Empty;
    [SerializeField, TextArea] private string description = string.Empty;
    [SerializeField] private Sprite icon = null;

    public string Id => id;
    public string DisplayName => displayName;
    public string Description => description;
    public Sprite Icon => icon;
}
