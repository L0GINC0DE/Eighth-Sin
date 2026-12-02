using UnityEngine;

public interface IItem
{
    string Id { get; }
    string DisplayName { get; }
    string Description { get; }
    Sprite Icon { get; }
}
