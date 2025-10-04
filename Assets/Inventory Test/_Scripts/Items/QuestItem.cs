using UnityEngine;

public class QuestItem : Item
{
    public QuestItem(ItemData itemData) : base(itemData)
    {
    }

    public override bool Use()
    {
        Debug.Log($"Quest item {ItemData.Name} cannot be used.");
        return false;
    }
}
