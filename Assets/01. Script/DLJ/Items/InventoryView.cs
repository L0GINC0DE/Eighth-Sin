using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Inventory 내용을 슬롯 프리팹으로 그린다. 전투 화면 오른쪽 아이템 박스의 Content 에 붙이면 됨.
/// 열고 닫는 연출은 ItemBoxUI 가 담당하고, 여기선 칸만 채운다.
/// </summary>
public class InventoryView : MonoBehaviour
{
    [SerializeField] private StageManager stageManager;
    [SerializeField] private Transform content;
    [SerializeField] private InventorySlotUI slotPrefab;

    private readonly List<InventorySlotUI> slots = new();
    private Inventory inventory;

    private void OnEnable()
    {
        if (stageManager == null) return;

        inventory = stageManager.Inventory;
        inventory.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        if (inventory == null) return;

        inventory.Changed -= Refresh;
        inventory = null;
    }

    private void Refresh()
    {
        if (inventory == null || content == null || slotPrefab == null) return;

        IReadOnlyList<ItemSO> items = inventory.Items;
        while (slots.Count < items.Count)
            slots.Add(Instantiate(slotPrefab, content));

        for (int i = 0; i < slots.Count; i++)
        {
            bool used = i < items.Count;
            slots[i].gameObject.SetActive(used);
            if (used) slots[i].Set(items[i]);
        }
    }
}
