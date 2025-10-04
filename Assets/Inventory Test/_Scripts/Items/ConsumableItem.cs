using UnityEngine;

public class ConsumableItem : Item
{
    public ConsumableItem(ItemData itemData) : base(itemData)
    {
    }

    public override bool Use()
    {
        Debug.Log($"Consumed {ItemData.Name}");
        return true;
    }
}
