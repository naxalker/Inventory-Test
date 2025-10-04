using NaughtyAttributes;
using UnityEngine;
using Zenject;

public class InventoryDebug : MonoBehaviour
{
    private Inventory _inventory;

    [Inject]
    private void Construct(Inventory inventory)
    {
        _inventory = inventory;
    }

    private void Awake()
    {
#if !UNITY_EDITOR
        Destroy(gameObject);
#endif
    }

    [Button("Add Sword")]
    private void AddSword()
    {
        var sword = new EquipableItem(Resources.Load<ItemData>("Configs/Items/Sword"));
        _inventory.AddItem(sword);
    }

    [Button("Add Potion")]
    private void AddPotion()
    {
        var potion = new ConsumableItem(Resources.Load<ItemData>("Configs/Items/Potion"));
        _inventory.AddItem(potion);
    }

    [Button("Add Key")]
    private void AddKey()
    {
        var key = new QuestItem(Resources.Load<ItemData>("Configs/Items/Key"));
        _inventory.AddItem(key);
    }

    [Button("Expand Inventory")]
    private void ExpandInventory()
    {
        _inventory.ExpandCapacity(1);
    }

    [Button("Reduce Inventory")]
    private void ReduceInventory()
    {
        _inventory.ReduceCapacity(1);
    }
}
