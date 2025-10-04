using NaughtyAttributes;
using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item Data")]
public class ItemData : ScriptableObject
{
    [Header("Info")]
    [field: SerializeField] public string Name { get; private set; }
    [field: SerializeField][field: ResizableTextArea] public string Description { get; private set; }
    [field: SerializeField] public ItemType Type { get; private set; }
    [field: SerializeField] public Sprite Icon { get; private set; }
    [field: SerializeField] public int MaxStackSize { get; private set; } = 1;
}