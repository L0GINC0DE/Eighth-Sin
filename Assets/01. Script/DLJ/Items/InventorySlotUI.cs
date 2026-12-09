using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 인벤토리 칸 하나. 아이콘만 보여준다.
/// </summary>
public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private Image icon;

    public void Set(ItemSO item)
    {
        if (icon == null) return;

        icon.sprite = item.Icon;
        icon.enabled = item.Icon != null;
    }
}
