using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

[RequireComponent(typeof(Image))]
public class InventorySlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
                            IBeginDragHandler, IEndDragHandler, IDragHandler, IDropHandler,
                            IPointerClickHandler
{
    [Header("Settings")]
    [SerializeField] private Sprite _selectedBackgroundSprite;
    [SerializeField] private Sprite _normalBackgroundSprite;

    [Header("Refereces")]
    [SerializeField] private Image _iconImage;
    [SerializeField] private TextMeshProUGUI _quantityText;

    private Image _backgroundImage;
    private CanvasGroup _canvasGroup;
    private SignalBus _signalBus;

    [Inject]
    private void Construct(SignalBus signalBus)
    {
        _signalBus = signalBus;
    }

    private void Awake()
    {
        _backgroundImage = GetComponent<Image>();
        _canvasGroup = GetComponentInChildren<CanvasGroup>();
    }

    public void Setup(Item item, int quantity)
    {
        if (item == null)
        {
            _iconImage.sprite = null;
            _iconImage.enabled = false;
            _quantityText.text = string.Empty;
        }
        else
        {
            _iconImage.enabled = true;

            if (_iconImage.sprite == null)
            {
                _canvasGroup.DOKill();

                _canvasGroup.DOFade(1, 0.2f).From(0);
            }

            _iconImage.sprite = item.ItemData.Icon;
            _quantityText.text = quantity.ToString();
        }
    }

    public void SetSelected(bool isSelected)
    {
        _backgroundImage.sprite = isSelected ? _selectedBackgroundSprite : _normalBackgroundSprite;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        _signalBus.Fire(new SlotClickedSignal(this));
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _signalBus.Fire(new SlotEnteredSignal(this));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _signalBus.Fire(new SlotExitedSignal(this));
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _signalBus.Fire(new SlotBeginDragSignal(this));
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _signalBus.Fire(new SlotEndDragSignal(this));
    }

    public void OnDrag(PointerEventData eventData)
    {
        _signalBus.Fire(new SlotDragSignal(this, eventData));
    }

    public void OnDrop(PointerEventData eventData)
    {
        _signalBus.Fire(new SlotDropSignal(this, eventData));
    }
}
