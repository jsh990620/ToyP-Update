using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class BackgroundManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Image fadeOverlay; // 상단 플레이 화면만 덮는 검은 Image

    [Header("5스테이지 단위 맵 변경")]
    [SerializeField] private GameObject[] stageBackgrounds;

    [Header("스테이지 번호 기준 (1부터 시작하면 체크)")]
    [SerializeField] private bool isOneBasedStage = true;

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

        SetFadeAlpha(0f);
    }

    private void Start()
    {
        TryInitializeFromSave();
    }

    private void Update()
    {
        // 타이틀에서 Continue로 넘어올 때 Start() 시점에 Data가 아직 없었다면,
        // Data가 준비된 첫 프레임에 암전 없이 즉시 해당 맵으로 세팅
        if (!hasInitializedStage)
        {
            TryInitializeFromSave();
            return;
        }

        int stage = GetCurrentStage();
        if (stage != lastCheckedStage)
        {
            lastCheckedStage = stage;
            // 일반 스테이지 변경 동기화 시에는 즉시 반영 (보스 암전은 TryStartStageTransition에서만 실행)
            ApplyBackgroundImmediate(stage);
        }
    }

    private void TryInitializeFromSave()
    {
        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManager>();

        if (gameManager == null || gameManager.Data == null) return;

        int initialStage = gameManager.Data.currentStage;
        lastCheckedStage = initialStage;
        hasInitializedStage = true;
        ApplyBackgroundImmediate(initialStage);
    }

    private int GetCurrentStage()
    {
        if (gameManager != null && gameManager.Data != null)
            return gameManager.Data.currentStage;

        return isOneBasedStage ? 1 : 0;
    }

    private int CalculateTargetIndex(int currentStage)
    {
        int adjustedStage = isOneBasedStage ? Mathf.Max(0, currentStage - 1) : Mathf.Max(0, currentStage);
        return Mathf.Clamp(adjustedStage / 5, 0, stageBackgrounds.Length - 1);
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

        if (targetIndex == currentBackgroundIndex) return false;

        lastCheckedStage = stage;
        hasInitializedStage = true;
        StartTransition(targetIndex);
        return true;
    }

    public float GetBlackoutReadyDelay()
    {
        return bossDeathWaitTime + fadeDuration + (blackHoldTime * 0.5f);
    }

    private void ApplyBackgroundImmediate(int currentStage)
    {
        if (stageBackgrounds == null || stageBackgrounds.Length == 0) return;

        int targetIndex = CalculateTargetIndex(currentStage);
        if (currentBackgroundIndex == targetIndex) return;

        currentBackgroundIndex = targetIndex;

        for (int i = 0; i < stageBackgrounds.Length; i++)
        {
            if (stageBackgrounds[i] == null) continue;
            stageBackgrounds[i].SetActive(i == targetIndex);
        }
    }

    private void StartTransition(int targetIndex)
    {
        if (transitionCoroutine != null)
            StopCoroutine(transitionCoroutine);

        transitionCoroutine = StartCoroutine(TransitionBackgroundRoutine(targetIndex));
    }

    private IEnumerator TransitionBackgroundRoutine(int targetIndex)
    {
        // 1. 보스 죽는 모션이 끝날 때까지 기존 맵 유지
        if (bossDeathWaitTime > 0f)
            yield return new WaitForSeconds(bossDeathWaitTime);

        // 2. 플레이 화면 페이드 아웃 (투명 -> 검은색 암전)
        yield return StartCoroutine(FadeRoutine(0f, 1f, fadeDuration));

        // 3. 완전히 어두워진 상태에서 다음 맵으로 배경 교체
        currentBackgroundIndex = targetIndex;
        for (int i = 0; i < stageBackgrounds.Length; i++)
        {
            if (stageBackgrounds[i] == null) continue;
            stageBackgrounds[i].SetActive(i == targetIndex);
        }

        if (blackHoldTime > 0f)
            yield return new WaitForSeconds(blackHoldTime);

        // 4. 새 맵과 새 스테이지 몬스터가 준비된 상태로 페이드 인 (검은색 -> 투명)
        yield return StartCoroutine(FadeRoutine(1f, 0f, fadeDuration));

        transitionCoroutine = null;
    }

    private IEnumerator FadeRoutine(float startAlpha, float endAlpha, float duration)
    {
        if (fadeOverlay == null || duration <= 0f)
        {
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
            yield return null;
        }

        SetFadeAlpha(endAlpha);
    }

    private void SetFadeAlpha(float alpha)
    {
        if (fadeOverlay == null) return;
        Color c = fadeOverlay.color;
        c.a = alpha;
        fadeOverlay.color = c;
    }
}