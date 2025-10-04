using UnityEngine;
using UnityEngine.EventSystems;

public class SlotClickedSignal
{
    public InventorySlotUI Slot { get; private set; }

    public SlotClickedSignal(InventorySlotUI slot)
    {
        Slot = slot;
    }
}

public class SlotEnteredSignal
{
    public InventorySlotUI Slot { get; private set; }

    public SlotEnteredSignal(InventorySlotUI slot)
    {
        Slot = slot;
    }
}

public class SlotExitedSignal
{
    public InventorySlotUI Slot { get; private set; }

    public SlotExitedSignal(InventorySlotUI slot)
    {
        Slot = slot;
    }
}

public class SlotBeginDragSignal
{
    public InventorySlotUI Slot { get; private set; }

    public SlotBeginDragSignal(InventorySlotUI slot)
    {
        Slot = slot;
    }
}

public class SlotEndDragSignal
{
    public InventorySlotUI Slot { get; private set; }

    public SlotEndDragSignal(InventorySlotUI slot)
    {
        Slot = slot;
    }
}

public class SlotDragSignal
{
    public InventorySlotUI Slot { get; private set; }
    public Vector2 Position { get; private set; }

    public SlotDragSignal(InventorySlotUI slot, PointerEventData eventData)
    {
        Slot = slot;
        Position = eventData.position;
    }
}

public class SlotDropSignal
{
    public InventorySlotUI SourceSlot { get; private set; }
    public InventorySlotUI TargetSlot { get; private set; }

    public SlotDropSignal(InventorySlotUI slot, PointerEventData eventData)
    {
        TargetSlot = slot;
        SourceSlot = eventData.pointerDrag?.GetComponent<InventorySlotUI>();
    }
}