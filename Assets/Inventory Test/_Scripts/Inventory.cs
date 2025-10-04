using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

[Serializable]
public class InventoryData
{
    public int Capacity;
    public List<SlotData> Slots = new List<SlotData>();
}

[Serializable]
public class SlotData
{
    public string ItemPath;
    public int Quantity;
}

public class Inventory : IInitializable
{
    public event Action<IReadOnlyList<InventorySlot>> OnInventoryChanged;

    private int _capacity;
    private List<InventorySlot> _slots = new List<InventorySlot>();

    public Inventory(int capacity)
    {
        _capacity = capacity;
    }

    public void Initialize()
    {
        LoadInventory();
        OnInventoryChanged?.Invoke(_slots);
    }

    public void AddItem(Item item, int quantity = 1)
    {
        while (quantity > 0)
        {
            var slot = _slots.FirstOrDefault(s => s.IsAvailableForItem(item));
            if (slot != null)
            {
                quantity -= slot.AddItem(item);
            }
            else
            {
                Debug.LogWarning("No available slot for item: " + item.ItemData.Name);
                break;
            }
        }

        NotifyInventoryChanged();
    }

    public bool UseItem(int index)
    {
        var slot = _slots[index];
        if (slot.UseItem())
        {
            NotifyInventoryChanged();
            return true;
        }

        return false;
    }

    public void DropItem(int index)
    {
        var slot = _slots[index];
        if (slot.RemoveItem())
        {
            NotifyInventoryChanged();
        }
    }

    public bool TryPackItems(int sourceIndex, int targetIndex)
    {
        var sourceSlot = _slots[sourceIndex];
        var targetSlot = _slots[targetIndex];

        if (sourceSlot.Item != null && sourceSlot.Item == targetSlot.Item)
        {
            int addedQuantity = targetSlot.AddItem(sourceSlot.Item, sourceSlot.Quantity);
            sourceSlot.RemoveItem(addedQuantity);

            NotifyInventoryChanged();
            return addedQuantity > 0;
        }

        return false;
    }

    public void SwapItems(int indexA, int indexB)
    {
        var temp = _slots[indexA];
        _slots[indexA] = _slots[indexB];
        _slots[indexB] = temp;

        NotifyInventoryChanged();
    }

    public void ExpandCapacity(int additionalSlots)
    {
        for (int i = 0; i < additionalSlots; i++)
        {
            _slots.Add(new InventorySlot());
        }
        _capacity += additionalSlots;
        NotifyInventoryChanged();
    }

    public void ReduceCapacity(int slotsToRemove)
    {
        int removed = 0;
        for (int i = _slots.Count - 1; i >= 0 && removed < slotsToRemove; i--)
        {
            if (_slots[i].Item == null)
            {
                _slots.RemoveAt(i);
                removed++;
            }
        }

        if (removed < slotsToRemove)
        {
            Debug.LogWarning("Not enough empty slots to remove. Removed " + removed + " slots.");
        }

        _capacity -= removed;
        NotifyInventoryChanged();
    }

    public void Sort()
    {
        _slots.Sort((a, b) =>
        {
            if (a.Item == null && b.Item == null) return 0;
            if (a.Item == null) return 1;
            if (b.Item == null) return -1;

            int typeComparison = a.Item.ItemData.Type.CompareTo(b.Item.ItemData.Type);
            if (typeComparison != 0) return typeComparison;

            return string.Compare(a.Item.ItemData.Name, b.Item.ItemData.Name, StringComparison.Ordinal);
        });

        NotifyInventoryChanged();
    }

    public ItemData GetItemData(int index) => _slots[index].Item?.ItemData;

    private void NotifyInventoryChanged()
    {
        OnInventoryChanged?.Invoke(_slots);
        SaveInventory();
    }

    private void SaveInventory()
    {
        var data = new InventoryData
        {
            Capacity = _capacity
        };

        foreach (var slot in _slots)
        {
            data.Slots.Add(new SlotData
            {
                ItemPath = slot.Item?.ItemData ? $"Configs/Items/{slot.Item.ItemData.name}" : null,
                Quantity = slot.Quantity
            });
        }
        PlayerPrefs.SetString("Inventory", JsonUtility.ToJson(data));
    }

    private void LoadInventory()
    {
        InventoryData data = null;
        if (PlayerPrefs.HasKey("Inventory"))
        {
            data = JsonUtility.FromJson<InventoryData>(PlayerPrefs.GetString("Inventory"));
            _capacity = data.Capacity;
        }

        for (int i = 0; i < _capacity; i++)
        {
            _slots.Add(new InventorySlot());
        }

        if (data != null)
        {
            for (int i = 0; i < data.Slots.Count && i < _slots.Count; i++)
            {
                var slotData = data.Slots[i];
                if (!string.IsNullOrEmpty(slotData.ItemPath))
                {
                    var itemData = Resources.Load<ItemData>(slotData.ItemPath);
                    if (itemData != null)
                    {
                        var item = CreateItem(itemData);
                        _slots[i].AddItem(item, slotData.Quantity);
                    }
                }
            }
        }
    }

    private Item CreateItem(ItemData itemData) => itemData.Type switch
    {
        ItemType.Consumable => new ConsumableItem(itemData),
        ItemType.Weapon => new EquipableItem(itemData),
        ItemType.Quest => new QuestItem(itemData),
        _ => throw new ArgumentException($"Unknown item type: {itemData.Type}")
    };
}
