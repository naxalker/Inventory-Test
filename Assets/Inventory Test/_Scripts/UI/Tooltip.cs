using DG.Tweening;
using TMPro;
using UnityEngine;

public class Tooltip : MonoBehaviour
{
    private TextMeshProUGUI _text;

    private void Awake()
    {
        _text = GetComponentInChildren<TextMeshProUGUI>();
        gameObject.SetActive(false);
    }

    public void Show(Vector3 position, string content, float delay = 0f)
    {
        gameObject.SetActive(true);

        _text.text = content;
        transform.position = position;

        transform.DOKill();

        transform.DOScale(Vector3.one, 0.2f)
                .From(Vector3.zero)
                .SetDelay(delay)
                .SetEase(Ease.OutBack);
    }

    public void Hide()
    {
        transform.DOKill();

        transform.DOScale(Vector3.zero, 0.2f)
                .SetEase(Ease.InBack)
                .OnComplete(() => gameObject.SetActive(false));
    }
}
