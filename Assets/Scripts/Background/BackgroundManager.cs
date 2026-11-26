using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[DisallowMultipleComponent]
public class BackgroundManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Image fadeOverlay; // 상단 플레이 화면만 덮는 검은 Image

    [Header("10스테이지 단위 맵 변경")]
    [SerializeField] private GameObject[] stageBackgrounds;

    [Header("맵 이름")]
    [SerializeField] private TMP_Text mapNameText;
    [SerializeField] private string[] mapNames = { "푸른들판", "깊은 숲", "설산" };
    [SerializeField, Min(0f)] private float mapNameHoldTime = 1f;
    private bool shownEntry;
    private enum TransitionKind { Entry, Change, Loop }

    [Header("맵 전환 암전 연출 타이밍 (초)")]
    [SerializeField] private float bossDeathWaitTime = 0.8f; // 보스 죽는 모션 대기 시간
    [SerializeField] private float fadeDuration = 0.25f;     // 어두워지고 밝아지는 시간
    [SerializeField] private float blackHoldTime = 0.1f;     // 완전히 어두운 상태 유지 시간

    private int currentBackgroundIndex = -1;
    private int lastCheckedStage = -1;
    private bool hasInitializedStage;
    private Coroutine transitionCoroutine;

    private void Awake()
    {
        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManager>();

        if (mapNameText) mapNameText.alpha = 0f;
        SetFadeAlpha(0f);
    }

    private BackgroundScroller[] activeScrollers = System.Array.Empty<BackgroundScroller>();
    private int pendingIndex = -1;
    public bool IsTransitioning => transitionCoroutine != null;

    private void Start()
    {
        TryInitializeFromSave();
    }

    private void Update()
    {
        if (!hasInitializedStage)
        {
            TryInitializeFromSave();
            return;
        }

        int stage = GetCurrentStage();
        if (stage != lastCheckedStage)
        {
            lastCheckedStage = stage;
            TryStartStageTransition();
        }
    }

    private void TryInitializeFromSave()
    {
        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManager>();

        if (gameManager == null || gameManager.Data == null || !gameManager.IsGameStarted) return;

        int initialStage = gameManager.Data.currentStage;
        lastCheckedStage = initialStage;
        hasInitializedStage = true;
        if (stageBackgrounds != null && stageBackgrounds.Length > 0)
        {
            int index = CalculateTargetIndex(initialStage);
            ActivateMap(index);
            if (!shownEntry)
            {
                shownEntry = true;
                SetFadeAlpha(1f);
                StartTransition(index, TransitionKind.Entry);
            }
        }
    }

    private int GetCurrentStage()
    {
        if (gameManager != null && gameManager.Data != null)
            return gameManager.Data.currentStage;

        return 1;
    }

    private int CalculateTargetIndex(int currentStage)
    {
        int adjustedStage = Mathf.Max(1, currentStage) - 1;
        return Mathf.Clamp(adjustedStage / 10, 0, stageBackgrounds.Length - 1);
    }

    /// <summary>
    /// BattleManager가 보스를 처치한 직후에만 호출합니다.
    /// 배경 교체가 필요하면 암전 코루틴을 시작하고 true를 반환합니다.
    /// </summary>
    public bool TryStartStageTransition()
    {
        if (stageBackgrounds == null || stageBackgrounds.Length == 0) return false;

        int stage = GetCurrentStage();
        int targetIndex = CalculateTargetIndex(stage);

        if (targetIndex == currentBackgroundIndex || targetIndex == pendingIndex) return false;

        lastCheckedStage = stage;
        hasInitializedStage = true;
        StartTransition(targetIndex, TransitionKind.Change);
        return true;
    }

    public float GetBlackoutReadyDelay()
    {
        return bossDeathWaitTime + fadeDuration + (blackHoldTime * 0.5f);
    }

    public void RequestLoop(BackgroundScroller source)
    {
        if (IsTransitioning || System.Array.IndexOf(activeScrollers, source) < 0) return;
        StartTransition(currentBackgroundIndex, TransitionKind.Loop);
    }

    private void ActivateMap(int targetIndex)
    {
        currentBackgroundIndex = targetIndex;
        for (int i = 0; i < stageBackgrounds.Length; i++)
        {
            if (stageBackgrounds[i]) stageBackgrounds[i].SetActive(i == targetIndex);
        }
        var root = stageBackgrounds[targetIndex];
        activeScrollers = root ? root.GetComponentsInChildren<BackgroundScroller>(true)
            : System.Array.Empty<BackgroundScroller>();
        foreach (var scroller in activeScrollers) scroller.BindManager(this);
    }

    private void StartTransition(int targetIndex, TransitionKind kind)
    {
        if (transitionCoroutine != null) StopCoroutine(transitionCoroutine);
        if (mapNameText) mapNameText.alpha = 0f;
        pendingIndex = targetIndex;
        transitionCoroutine = StartCoroutine(Transition(targetIndex, kind));
    }

    private IEnumerator Transition(int targetIndex, TransitionKind kind)
    {
        if (kind == TransitionKind.Change && bossDeathWaitTime > 0f)
            yield return new WaitForSeconds(bossDeathWaitTime);

        float alpha = fadeOverlay ? fadeOverlay.color.a : 0f;
        if (kind != TransitionKind.Entry) yield return FadeRoutine(alpha, 1f, fadeDuration);
        if (targetIndex != currentBackgroundIndex) ActivateMap(targetIndex);
        foreach (var scroller in activeScrollers) scroller.Rewind();

        bool showName = kind != TransitionKind.Loop && mapNameText && mapNames != null
            && targetIndex < mapNames.Length && !string.IsNullOrWhiteSpace(mapNames[targetIndex]);
        float hold = blackHoldTime;
        if (showName)
        {
            mapNameText.text = mapNames[targetIndex];
            mapNameText.alpha = 1f;
            hold = Mathf.Max(hold, mapNameHoldTime);
        }
        if (hold > 0f) yield return new WaitForSeconds(hold);
        yield return FadeRoutine(1f, 0f, fadeDuration, showName);
        pendingIndex = -1;
        transitionCoroutine = null;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        transitionCoroutine = null;
        pendingIndex = -1;
        hasInitializedStage = false;
        if (mapNameText) mapNameText.alpha = 0f;
        SetFadeAlpha(0f);
    }

    private IEnumerator FadeRoutine(float startAlpha, float endAlpha, float duration, bool fadeName = false)
    {
        if (fadeOverlay == null || duration <= 0f)
        {
            if (fadeName) mapNameText.alpha = endAlpha;
            SetFadeAlpha(endAlpha);
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float alpha = Mathf.SmoothStep(startAlpha, endAlpha, t);
            SetFadeAlpha(alpha);
            if (fadeName) mapNameText.alpha = alpha;
            yield return null;
        }

        SetFadeAlpha(endAlpha);
        if (fadeName) mapNameText.alpha = endAlpha;
    }

    private void SetFadeAlpha(float alpha)
    {
        if (fadeOverlay == null) return;
        Color c = fadeOverlay.color;
        c.a = alpha;
        fadeOverlay.color = c;
    }
}