using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class DragItemUI : MonoBehaviour
{
    private const float OFFSET_Y = 40f;

    private Image _image;

    private void Awake()
    {
        _image = GetComponent<Image>();
        Hide();
    }

    public void Show(Sprite sprite)
    {
        _image.sprite = sprite;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Move(Vector2 dragPosition)
    {
        transform.position = dragPosition + new Vector2(0, OFFSET_Y);
    }
}
