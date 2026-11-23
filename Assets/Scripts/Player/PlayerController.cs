using System.Collections;
using UnityEngine;

// SPUM 캐릭터의 자동 전투 애니메이션과 배경 스크롤 연동을 담당합니다.
// 실제 피해량, HP, 공격 타이밍은 BattleManager가 관리합니다.
[DisallowMultipleComponent]
public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Animator spumAnimator;
    [SerializeField] private BackgroundScroller backgroundScroller; // 배경 스크롤러 연결

    [Header("Animator Parameters (SPUM v188 기본값 세팅 완료)")]
    [SerializeField] private string attackTrigger = "2_Attack";
    [SerializeField] private string hitTrigger = "3_Damage";
    [SerializeField] private string deathTrigger = "4_Death";
    [SerializeField] private string runBool = "1_Move";
    [SerializeField] private string idleBool = "";

    [Header("다음 몬스터 등장 시 달리기 & 배경 스크롤 연출")]
    [SerializeField] private bool playRunOnSpawn = true;
    [SerializeField, Min(0f)] private float runDuration = 1.0f;

    private BattleManager battleManager;
    private Coroutine runRoutine;
    private bool initialized;
    private bool isDead;
    private bool isRunning;

    public Animator SpumAnimator => spumAnimator;

    private void Awake()
    {
        if (spumAnimator == null)
            spumAnimator = GetComponentInChildren<Animator>(true);
    }

    private void Start()
    {
        // if (spumAnimator == null)
        //     spumAnimator = GetComponentInChildren<Animator>(true);

        // // [테스트용] GameManager 연결 전 달리기 + 배경 스크롤 동작 확인
        // SetRunning(true);
        if (gameManager == null || gameManager.Battle == null || spumAnimator == null)
        {
            Debug.LogError("PlayerController: GameManager와 SPUM Animator를 Inspector에 연결하세요.", this);
            enabled = false;
            return;
        }

        battleManager = gameManager.Battle;
        initialized = true;
        Subscribe();
        SetRunning(false); // 처음에는 Idle 및 배경 정지

        if (!HasParameter(attackTrigger, AnimatorControllerParameterType.Trigger))
            Debug.LogWarning($"PlayerController: Attack Trigger '{attackTrigger}'를 SPUM Animator에서 찾지 못했습니다.", this);
    }

    private void OnEnable()
    {
        // 최초 OnEnable은 GameManager.Awake보다 먼저 실행될 수 있으므로 Start에서 연결합니다.
        if (initialized) Subscribe();
    }

    private void OnDisable()
    {
        Unsubscribe();
        StopRun();
        SetRunning(false);
    }

    private void Subscribe()
    {
        if (battleManager == null) return;
        // 중복 구독을 방지합니다.
        Unsubscribe();
        battleManager.PlayerAttacked += HandlePlayerAttacked;
        battleManager.EnemyAttacked += HandleEnemyAttacked;
        battleManager.EnemySpawned += HandleEnemySpawned;
    }

    private void Unsubscribe()
    {
        if (battleManager == null) return;
        battleManager.PlayerAttacked -= HandlePlayerAttacked;
        battleManager.EnemyAttacked -= HandleEnemyAttacked;
        battleManager.EnemySpawned -= HandleEnemySpawned;
    }

    private void HandlePlayerAttacked()
    {
        // 사망 상태거나 다음 몬스터로 달려가는 중에는 공격 모션 생략
        if (isDead || isRunning) return;
        TrySetTrigger(attackTrigger);
    }

    private void HandleEnemyAttacked()
    {
        if (battleManager == null || isDead || isRunning) return;

        if (battleManager.PlayerHp <= 0)
        {
            isDead = true;
            StopRun();
            SetRunning(false);
            TrySetBool(idleBool, false);
            TrySetTrigger(deathTrigger);
        }
        else
        {
            TrySetTrigger(hitTrigger);
        }
    }

    private void HandleEnemySpawned(EnemySnapshot enemy)
    {
        if (spumAnimator == null) return;

        // 이전 적에게 죽은 뒤 새 적이 나오면 Animator를 기본 상태로 복구합니다.
        if (isDead)
        {
            spumAnimator.Rebind();
            spumAnimator.Update(0f);
            isDead = false;
        }

        StopRun();
        SetRunning(false);

        if (playRunOnSpawn && runDuration > 0f && HasParameter(runBool, AnimatorControllerParameterType.Bool))
            runRoutine = StartCoroutine(RunToNextEnemyRoutine());
    }

    private IEnumerator RunToNextEnemyRoutine()
    {
        SetRunning(true);
        yield return new WaitForSeconds(runDuration);
        SetRunning(false);
        runRoutine = null;
    }

    private void StopRun()
    {
        if (runRoutine == null) return;
        StopCoroutine(runRoutine);
        runRoutine = null;
    }

    private void SetRunning(bool running)
    {
        isRunning = running;

        // 1. 캐릭터 달리기/대기 애니메이션 전환
        TrySetBool(runBool, running);
        TrySetBool(idleBool, !running);

        // 2. 캐릭터가 달릴 때만 배경 스크롤 작동, 멈추면 배경 정지
        if (backgroundScroller != null)
            backgroundScroller.SetScrolling(running);
    }

    private void TrySetTrigger(string name)
    {
        if (HasParameter(name, AnimatorControllerParameterType.Trigger))
            spumAnimator.SetTrigger(name);
    }

    private void TrySetBool(string name, bool value)
    {
        if (HasParameter(name, AnimatorControllerParameterType.Bool))
            spumAnimator.SetBool(name, value);
    }

    private bool HasParameter(string name, AnimatorControllerParameterType type)
    {
        if (spumAnimator == null || string.IsNullOrWhiteSpace(name)) return false;
        foreach (AnimatorControllerParameter parameter in spumAnimator.parameters)
        {
            if (parameter.name == name && parameter.type == type)
                return true;
        }
        return false;
    }
}