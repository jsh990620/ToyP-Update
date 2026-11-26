using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class EnemyHitFlash : MonoBehaviour
{
    [SerializeField] private SpriteRenderer[] targetRenderers;

    [Header("일반 피격 플래시")]
    [SerializeField] private Color normalFlashColor = new Color(1f, 1f, 1f, 0.85f);
    [SerializeField] private float normalFlashDuration = 0.06f;

    [Header("크리티컬 피격 플래시")]
    [SerializeField] private Color critFlashColor = new Color(1f, 0.92f, 0.35f, 1f);
    [SerializeField] private float critFlashDuration = 0.11f;

    private Coroutine flashRoutine;
    private Color[] originalColors;

    private void Awake()
    {
        if (targetRenderers == null || targetRenderers.Length == 0)
            targetRenderers = GetComponentsInChildren<SpriteRenderer>(true);

        CacheOriginalColors();
    }

    private void OnEnable()
    {
        // 풀링이나 재사용 시 원래 색상 복구
        RestoreOriginalColors();
    }

    private void OnDisable()
    {
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            flashRoutine = null;
        }
        RestoreOriginalColors();
    }

    public void PlayFlash(bool isCritical)
    {
        if (!isActiveAndEnabled) return;
        if (targetRenderers == null || targetRenderers.Length == 0) return;

        if (originalColors == null || originalColors.Length != targetRenderers.Length)
            CacheOriginalColors();

        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        Color flashColor = isCritical ? critFlashColor : normalFlashColor;
        float duration = isCritical ? critFlashDuration : normalFlashDuration;
        flashRoutine = StartCoroutine(FlashRoutine(flashColor, duration));
    }

    private IEnumerator FlashRoutine(Color flashColor, float duration)
    {
        SetColor(flashColor);
        yield return new WaitForSeconds(duration);
        RestoreOriginalColors();
        flashRoutine = null;
    }

    private void SetColor(Color color)
    {
        for (int i = 0; i < targetRenderers.Length; i++)
        {
            if (targetRenderers[i] != null)
                targetRenderers[i].color = color;
        }
    }

    private void RestoreOriginalColors()
    {
        if (targetRenderers == null || originalColors == null) return;

        int count = Mathf.Min(targetRenderers.Length, originalColors.Length);
        for (int i = 0; i < count; i++)
        {
            if (targetRenderers[i] != null)
                targetRenderers[i].color = originalColors[i];
        }
    }

    private void CacheOriginalColors()
    {
        if (targetRenderers == null) return;

        originalColors = new Color[targetRenderers.Length];
        for (int i = 0; i < targetRenderers.Length; i++)
        {
            originalColors[i] = targetRenderers[i] != null ? targetRenderers[i].color : Color.white;
        }
    }
}