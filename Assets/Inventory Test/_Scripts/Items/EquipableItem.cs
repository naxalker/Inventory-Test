using UnityEngine;

public class EquipableItem : Item
{
    public EquipableItem(ItemData itemData) : base(itemData)
    {
    }

    public override bool Use()
    {
        Debug.Log($"Equipped {ItemData.Name}");
        return true;
    }
}
