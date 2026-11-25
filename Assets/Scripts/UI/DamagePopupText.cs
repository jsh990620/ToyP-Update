using System.Collections;
using TMPro;
using UnityEngine;

public class DamagePopupText : MonoBehaviour
{
    [SerializeField] private TMP_Text textMesh;

    [Header("연출 설정")]
    [SerializeField] private float floatSpeed = 1.2f;
    [SerializeField] private float duration = 0.55f;
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color critColor = new Color(1f, 0.85f, 0.15f, 1f);
    [SerializeField] private float critScaleMultiplier = 1.3f;

    public void Setup(int damage, bool isCritical)
    {
        if (textMesh == null)
            textMesh = GetComponentInChildren<TMP_Text>(true);
        if (textMesh == null)
        {
            Destroy(gameObject);
            return;
        }

        if (isCritical)
        {
            textMesh.text = $"{damage:N0}!";
            textMesh.color = critColor;
            transform.localScale *= critScaleMultiplier;
        }
        else
        {
            textMesh.text = $"{damage:N0}";
            textMesh.color = normalColor;
        }

        StartCoroutine(AnimateAndDestroy());
    }

    private IEnumerator AnimateAndDestroy()
    {
        float elapsed = 0f;
        Color startColor = textMesh.color;
        Vector3 startScale = transform.localScale;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            transform.position += Vector3.up * (floatSpeed * Time.deltaTime);

            float punch = t < 0.2f ? Mathf.Lerp(1.2f, 1f, t / 0.2f) : 1f;
            transform.localScale = startScale * punch;

            if (t > 0.5f)
            {
                float alpha = Mathf.Lerp(1f, 0f, (t - 0.5f) / 0.5f);
                textMesh.color = new Color(startColor.r, startColor.g, startColor.b, alpha);
            }

            yield return null;
        }

        Destroy(gameObject);
    }
}