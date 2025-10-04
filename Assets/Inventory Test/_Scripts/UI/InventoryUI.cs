using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class InventoryUI : MonoBehaviour
{
    [Header("Main Panel")]
    [SerializeField] private Transform _slotsParent;
    [SerializeField] private InventorySlotUI _slotPrefab;
    [SerializeField] private Tooltip _tooltip;
    [SerializeField] private DragItemUI _dragItemUI;

    [Header("Side Panel")]
    [SerializeField] private GameObject _sidePanel;
    [SerializeField] private Button _sortButton;
    [SerializeField] private Image _itemIconImage;
    [SerializeField] private TextMeshProUGUI _itemNameText;
    [SerializeField] private TextMeshProUGUI _itemDescriptionText;
    [SerializeField] private Button _useButton;
    [SerializeField] private Button _dropButton;

    private List<InventorySlotUI> _slotUIs = new List<InventorySlotUI>();
    private int _currentSelectedIndex = -1;

    private Inventory _inventory;
    private DiContainer _container;

    [Inject]
    private void Construct(Inventory inventory, DiContainer container, SignalBus signalBus)
    {
        _inventory = inventory;
        _container = container;

        signalBus.Subscribe<SlotClickedSignal>(SlotClickedHandler);
        signalBus.Subscribe<SlotEnteredSignal>(SlotEnteredHandler);
        signalBus.Subscribe<SlotExitedSignal>(SlotExitedHandler);
        signalBus.Subscribe<SlotBeginDragSignal>(SlotBeginDragHandler);
        signalBus.Subscribe<SlotEndDragSignal>(SlotEndDragHandler);
        signalBus.Subscribe<SlotDragSignal>(SlotDragHandler);
        signalBus.Subscribe<SlotDropSignal>(SlotDropHandler);
    }

    private void Awake()
    {
        _inventory.OnInventoryChanged += InventoryChangedHandler;
        _useButton.onClick.AddListener(() => UseButtonClickedHandler());
        _dropButton.onClick.AddListener(() => DropButtonClickedHandler());
        _sortButton.onClick.AddListener(() => _inventory.Sort());
    }

    private void OnDestroy()
    {
        _inventory.OnInventoryChanged -= InventoryChangedHandler;
    }

    private void InventoryChangedHandler(IReadOnlyList<InventorySlot> slots)
    {
        int i;

        for (i = 0; i < slots.Count; i++)
        {
            if (i >= _slotUIs.Count)
            {
                var slotUIObj =
                    _container.InstantiatePrefabForComponent<InventorySlotUI>(_slotPrefab, _slotsParent);
                _slotUIs.Add(slotUIObj);
            }

            _slotUIs[i].Setup(slots[i].Item, slots[i].Quantity);
        }

        while (i < _slotUIs.Count)
        {
            Destroy(_slotUIs[i].gameObject);
            _slotUIs.RemoveAt(i);
            i++;
        }

        UpdateSidePanel();
    }

    private void UseButtonClickedHandler()
    {
        if (_currentSelectedIndex < 0) return;

        _inventory.UseItem(_currentSelectedIndex);
    }

    private void DropButtonClickedHandler()
    {
        if (_currentSelectedIndex < 0) return;

        _inventory.DropItem(_currentSelectedIndex);
    }

    private void UpdateSidePanel()
    {
        if (_currentSelectedIndex < 0) return;

        var itemData = _inventory.GetItemData(_currentSelectedIndex);

        if (itemData != null)
        {
            _sidePanel.SetActive(true);

            _itemIconImage.sprite = itemData.Icon;
            _itemNameText.text = itemData.Name;
            _itemDescriptionText.text = itemData.Description;
            _useButton.interactable = itemData.Type != ItemType.Quest;
            _dropButton.interactable = itemData.Type != ItemType.Quest;
        }
        else
        {
            _sidePanel.SetActive(false);
        }
    }

    private void SlotClickedHandler(SlotClickedSignal signal)
    {
        SetSelectedSlot(_slotUIs.IndexOf(signal.Slot));
    }

    private void SlotEnteredHandler(SlotEnteredSignal signal)
    {
        if (_dragItemUI.gameObject.activeSelf) return;

        var itemData = _inventory.GetItemData(_slotUIs.IndexOf(signal.Slot));

        if (itemData)
        {
            Vector3 position = signal.Slot.transform.position + new Vector3(0, -120, 0);
            string content = $"<b>{itemData.Name}:</b> {itemData.Description}";

            _tooltip.Show(position, content, 0.5f);
        }
    }

    private void SlotExitedHandler()
    {
        if (_dragItemUI.gameObject.activeSelf) return;

        _tooltip.Hide();
    }

    private void SlotBeginDragHandler(SlotBeginDragSignal signal)
    {
        if (signal.Slot == null) return;

        var itemData = _inventory.GetItemData(_slotUIs.IndexOf(signal.Slot));

        if (itemData)
        {
            _dragItemUI.Show(itemData.Icon);
            _tooltip.Hide();
        }
    }

    private void SlotEndDragHandler()
    {
        _dragItemUI.Hide();
    }

    private void SlotDragHandler(SlotDragSignal signal)
    {
        _dragItemUI.Move(signal.Position);
    }

    private void SlotDropHandler(SlotDropSignal signal)
    {
        var sourceSlot = signal.SourceSlot;
        var targetSlot = signal.TargetSlot;

        if (
            sourceSlot != null
            && targetSlot != null
            && targetSlot != sourceSlot
        )
        {
            int sourceIndex = _slotUIs.IndexOf(sourceSlot);
            int targetIndex = _slotUIs.IndexOf(targetSlot);

            if (_inventory.TryPackItems(sourceIndex, targetIndex) == false)
            {
                _inventory.SwapItems(sourceIndex, targetIndex);
            }

            SetSelectedSlot(targetIndex);
        }
    }

    private void SetSelectedSlot(int index)
    {
        if (_currentSelectedIndex >= 0)
            _slotUIs[_currentSelectedIndex].SetSelected(false);

        _currentSelectedIndex = index;
        _slotUIs[_currentSelectedIndex].SetSelected(true);

        UpdateSidePanel();
    }
}
