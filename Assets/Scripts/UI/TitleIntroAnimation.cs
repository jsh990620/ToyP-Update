
using System;
using UnityEngine;

public class TitleIntroAnimation : MonoBehaviour
{
    public enum AnimationType
    {
        None,
        Float,
        Pulse,
        Bounce
    }

    [Serializable]
    public class TitleElement
    {
        public CanvasGroup group;
        public AnimationType animationType;

        public float amplitude = 8f;
        public float speed = 2f;
        public float scaleAmount = 0.04f;
        public float offset = 0f;

        public bool allowInput;

        [NonSerialized] public RectTransform rect;
        [NonSerialized] public Vector2 originPosition;
        [NonSerialized] public Vector3 originScale;
    }

    [Header("등장 순서")]
    [SerializeField] private TitleElement[] elements;

    [Header("등장 애니메이션")]
    [SerializeField] private float startDelay = 0.3f;
    [SerializeField] private float fadeDuration = 0.5f;
    [SerializeField] private float interval = 0.2f;

    private float elapsed;
    private float totalDuration;

    private void OnEnable()
    {
        elapsed = 0f;

        totalDuration = startDelay
            + Mathf.Max(0, elements.Length - 1) * interval
            + fadeDuration;

        foreach (TitleElement element in elements)
        {
            if (element.group == null) continue;

            element.rect =
                element.group.GetComponent<RectTransform>();

            element.originPosition =
                element.rect.anchoredPosition;

            element.originScale =
                element.rect.localScale;

            // 처음에는 투명하고 클릭할 수 없음
            element.group.alpha = 0f;
            element.group.interactable = false;
            element.group.blocksRaycasts = false;
        }
    }

    private void Update()
    {
        elapsed += Time.deltaTime;

        for (int i = 0; i < elements.Length; i++)
        {
            TitleElement element = elements[i];

            if (element.group == null) continue;

            float appearTime = startDelay + i * interval;
            float localTime = elapsed - appearTime;

            // 아직 등장할 시간이 아님
            if (localTime < 0f) continue;

            // Fade In
            float progress = Mathf.Clamp01(
                localTime / Mathf.Max(0.01f, fadeDuration));

            element.group.alpha =
                Mathf.SmoothStep(0f, 1f, progress);

            // 등장이 끝나면 반복 애니메이션 시작
            if (progress >= 1f)
            {
                PlayIdleAnimation(
                    element, localTime - fadeDuration);
            }

            // 전체 등장 완료 후 버튼 조작 허용
            bool canInput =
                elapsed >= totalDuration && element.allowInput;

            element.group.interactable = canInput;
            element.group.blocksRaycasts = canInput;
        }
    }

    private void PlayIdleAnimation(
        TitleElement element, float time)
    {
        float wave = Mathf.Sin(
            time * element.speed + element.offset);

        switch (element.animationType)
        {
            case AnimationType.None:
                break;

            case AnimationType.Float:

                element.rect.anchoredPosition =
                    element.originPosition
                    + Vector2.up * wave * element.amplitude;

                break;

            case AnimationType.Pulse:

                float scale =
                    1f + wave * element.scaleAmount;

                element.rect.localScale =
                    element.originScale * scale;

                break;

            case AnimationType.Bounce:

                float jump = Mathf.Abs(wave);

                element.rect.anchoredPosition =
                    element.originPosition
                    + Vector2.up * jump * element.amplitude;

                float x = Mathf.Lerp(
                    1f + element.scaleAmount,
                    1f - element.scaleAmount,
                    jump);

                float y = Mathf.Lerp(
                    1f - element.scaleAmount,
                    1f + element.scaleAmount,
                    jump);

                element.rect.localScale = new Vector3(
                    element.originScale.x * x,
                    element.originScale.y * y,
                    element.originScale.z);

                break;
        }
    }

    private void OnDisable()
    {
        foreach (TitleElement element in elements)
        {
            if (element.rect == null) continue;

            if (element.animationType == AnimationType.Float ||
                element.animationType == AnimationType.Bounce)
            {
                element.rect.anchoredPosition =
                    element.originPosition;
            }

            if (element.animationType == AnimationType.Pulse ||
                element.animationType == AnimationType.Bounce)
            {
                element.rect.localScale =
                    element.originScale;
            }
        }
    }
}
