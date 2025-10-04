using UnityEngine;

public class InventorySlot
{
    public Item Item { get; private set; }
    public int Quantity { get; private set; }

    private int _capacity;

    public int AddItem(Item item, int addQuantity = 1)
    {
        int initialQuantity = Quantity;

        if (Item == null)
        {
            Item = item;
            _capacity = item.ItemData.MaxStackSize;
            Quantity = Mathf.Min(Quantity + addQuantity, _capacity);
        }
        else if (Item == item)
        {
            Quantity = Mathf.Min(Quantity + addQuantity, _capacity);
        }

        return Quantity - initialQuantity;
    }

    public bool RemoveItem(int amount = 1)
    {
        if (amount > Quantity)
        {
            amount = Quantity;
            Debug.LogWarning("Attempted to remove more items than available. Adjusting amount to available quantity.");
        }

        if (Item != null)
        {
            Quantity -= amount;

            if (Quantity <= 0)
            {
                Item = null;
                Quantity = 0;
            }

            return true;
        }

        return false;
    }

    public bool UseItem()
    {
        if (Item != null && Item.Use())
        {
            Quantity--;
            if (Quantity <= 0)
            {
                Item = null;
                Quantity = 0;
            }
            return true;
        }
        return false;
    }

    public bool IsAvailableForItem(Item item)
    {
        return Item == null || (Item == item && Quantity < _capacity);
    }

#if UNITY_EDITOR
    public string GetItemDetails()
    {
        if (Item == null)
            return "Empty Slot";
        return $"{Item.ItemData.Name} x{Quantity}";
    }
#endif
}
