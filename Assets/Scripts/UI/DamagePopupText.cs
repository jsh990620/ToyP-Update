using TMPro;
using UnityEngine;
using UnityEngine.Pool;

public class DamagePopupText : MonoBehaviour
{
    [SerializeField] private TMP_Text textMesh;

    [Header("연출 설정")]
    [SerializeField] private float floatSpeed = 1.2f;
    [SerializeField, Min(0f)] private float duration = 0.55f;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color critColor = new Color(1f, 0.85f, 0.15f, 1f);
    [SerializeField] private float critScaleMultiplier = 1.3f;

    private IObjectPool<DamagePopupText> pool;
    private Vector3 originalScale;
    private Vector3 startPosition;
    private Vector3 startScale;
    private Color startColor;
    private float elapsed;

    internal void BindPool(IObjectPool<DamagePopupText> owner)
    {
        pool = owner;
        originalScale = transform.localScale;
        if (textMesh == null)
            textMesh = GetComponentInChildren<TMP_Text>(true);
    }

    internal void ResetForReuse()
    {
        elapsed = 0f;
        transform.localScale = originalScale;
        if (textMesh != null)
        {
            textMesh.text = string.Empty;
            textMesh.color = normalColor;
        }
    }

    internal void Play(Vector3 position, int damage, bool isCritical)
    {
        if (textMesh == null)
        {
            pool.Release(this);
            return;
        }

        transform.SetPositionAndRotation(position, Quaternion.identity);
        textMesh.text = isCritical ? $"{damage:N0}!" : $"{damage:N0}";
        startColor = isCritical ? critColor : normalColor;
        textMesh.color = startColor;
        startPosition = position;
        startScale = isCritical ? originalScale * critScaleMultiplier : originalScale;
        transform.localScale = startScale;

        gameObject.SetActive(true);
    }

    private void Update()
    {
        if (elapsed >= duration)
        {
            pool.Release(this);
            return;
        }

        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / duration);
        float rise = 1f - (1f - t) * (1f - t);
        Vector3 endPosition = startPosition + Vector3.up * (floatSpeed * duration);
        transform.position = Vector3.Lerp(startPosition, endPosition, rise);
        transform.localScale = startScale * Mathf.SmoothStep(1.2f, 1f, t / 0.2f);

        Color color = startColor;
        color.a *= 1f - Mathf.SmoothStep(0f, 1f, (t - 0.5f) / 0.5f);
        textMesh.color = color;
    }
}
