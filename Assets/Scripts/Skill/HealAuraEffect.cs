using UnityEngine;

public class HealAuraEffect : MonoBehaviour
{
    [Header("연출 설정")]
    [SerializeField] private float duration = 0.65f;     // 전체 유지 시간
    [SerializeField] private float floatDistance = 0.35f; // 위로 살짝 떠오르는 거리
    [SerializeField] private float maxAlpha = 0.9f;      // 최대 불투명도

    private SpriteRenderer[] renderers;
    private float elapsed;

    private void Awake()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>();
        SetAlpha(0f);
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / duration);

        // 1. 크기는 고정한 채 위로 아주 살짝만 떠오름
        transform.position += Vector3.up * ((floatDistance / duration) * Time.deltaTime);

        // 2. 초반 20% 동안 빠르게 나타났다가(Fade In), 나머지 시간 동안 서서히 사라짐(Fade Out)
        float alpha = (t < 0.2f)
            ? Mathf.Lerp(0f, maxAlpha, t / 0.2f)
            : Mathf.Lerp(maxAlpha, 0f, (t - 0.2f) / 0.8f);

        SetAlpha(alpha);

        // 3. 끝나면 자동 삭제
        if (elapsed >= duration)
        {
            Destroy(gameObject);
        }
    }

    private void SetAlpha(float alpha)
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null) continue;
            Color c = renderers[i].color;
            c.a = alpha;
            renderers[i].color = c;
        }
    }
}