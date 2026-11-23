using System.Collections;
using UnityEngine;

// SPUM 캐릭터의 자동 전투 애니메이션만 담당합니다.
// 실제 피해량, HP, 공격 타이밍은 BattleManager가 관리합니다.
[DisallowMultipleComponent]
public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Animator spumAnimator;

    [Header("Animator Parameters (실제 SPUM 컨트롤러에 맞게 입력)")]
    [SerializeField] private string attackTrigger = "Attack";
    [SerializeField] private string hitTrigger = "";
    [SerializeField] private string deathTrigger = "";
    [SerializeField] private string runBool = "";
    [SerializeField] private string idleBool = "";

    [Header("다음 몬스터 등장 시 달리기 연출 (선택)")]
    [SerializeField] private bool playRunOnSpawn = true;
    [SerializeField, Min(0f)] private float runDuration = 0.4f;

    private BattleManager battleManager;
    private Coroutine runRoutine;
    private bool initialized;
    private bool isDead;

    public Animator SpumAnimator => spumAnimator;

    private void Awake()
    {
        if (spumAnimator == null)
            spumAnimator = GetComponentInChildren<Animator>(true);
    }

    private void Start()
    {
        if (gameManager == null || gameManager.Battle == null || spumAnimator == null)
        {
            Debug.LogError("PlayerController: GameManager와 SPUM Animator를 Inspector에 연결하세요.", this);
            enabled = false;
            return;
        }

        battleManager = gameManager.Battle;
        initialized = true;
        Subscribe();
        SetRunning(false); // 처음에는 Idle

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
        if (isDead) return;
        TrySetTrigger(attackTrigger);
    }

    private void HandleEnemyAttacked()
    {
        if (battleManager == null || isDead) return;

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
        TrySetBool(runBool, running);
        TrySetBool(idleBool, !running);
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
