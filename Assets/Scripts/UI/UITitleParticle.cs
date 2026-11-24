using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class UITitleParticle : MonoBehaviour
{
    [SerializeField] private float moveRange = 30f;
    [SerializeField] private float speed = 1f;

    private RectTransform rect;
    private Image image;

    private Vector2 originPosition;
    private Color originColor;

    private float offset;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        image = GetComponent<Image>();

        originPosition = rect.anchoredPosition;
        originColor = image.color;

        offset = Random.Range(0f, Mathf.PI * 2f);

        image.raycastTarget = false;
    }

    private void Update()
    {
        float time = Time.time * speed + offset;

        float x = Mathf.Sin(time) * moveRange * 0.3f;
        float y = Mathf.Sin(time * 0.7f) * moveRange;

        rect.anchoredPosition =
            originPosition + new Vector2(x, y);

        Color color = originColor;

        color.a = originColor.a * Mathf.Lerp(
            0.1f,
            1f,
            (Mathf.Sin(time) + 1f) * 0.5f);

        image.color = color;
    }
}