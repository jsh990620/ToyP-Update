using UnityEngine;

// SPUM 캐릭터의 자동 전투 애니메이션만 담당합니다.
// 실제 피해량, HP, 공격 타이밍은 BattleManager가 관리합니다.
[DisallowMultipleComponent]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private SkillManager skillManager;
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Animator spumAnimator;

    [Header("Animator Parameters (실제 SPUM 컨트롤러에 맞게 입력)")]
    [SerializeField] private string attackTrigger = "Attack";
    [SerializeField] private string critAttackTrigger = "CritAttack";
    [SerializeField] private string hitTrigger = "";
    [SerializeField] private string deathTrigger = "";
    [SerializeField] private string runBool = "";
    [SerializeField] private string idleBool = "";

    [Header("몬스터가 접근하는 동안 제자리 달리기")]
    [SerializeField] private bool runWhileApproaching = true;

    [Header("플레이어 공격 효과음")]
    [SerializeField] private AudioSource attackAudioSource;
    [SerializeField] private AudioClip swordSlashClip;

    private BattleManager battleManager;
    private bool initialized;
    private bool isDead;

    public Animator SpumAnimator => spumAnimator;

    private void Awake()
    {
        if (spumAnimator == null)
            spumAnimator = GetComponentInChildren<Animator>(true);

        if (skillManager == null)
            skillManager = FindFirstObjectByType<SkillManager>();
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
        SetRunning(runWhileApproaching && battleManager.CurrentEnemy != null && !battleManager.IsCombatActive);

        if (!HasParameter(attackTrigger, AnimatorControllerParameterType.Trigger))
            Debug.LogWarning($"PlayerController: Attack Trigger '{attackTrigger}'를 SPUM Animator에서 찾지 못했습니다.", this);
            
        if (!string.IsNullOrWhiteSpace(critAttackTrigger) &&
                !HasParameter(critAttackTrigger, AnimatorControllerParameterType.Trigger))
            Debug.LogWarning($"PlayerController: Critical Attack Trigger '{critAttackTrigger}'를 SPUM Animator에서 찾지 못했습니다.", this);

    }

    private void OnEnable()
    {
        // 최초 OnEnable은 GameManager.Awake보다 먼저 실행될 수 있으므로 Start에서 연결합니다.
        if (initialized) Subscribe();
    }

    private void OnDisable()
    {
        Unsubscribe();
        SetRunning(false);
    }

    private void Subscribe()
    {
        if (battleManager == null) return;
        // 중복 구독을 방지합니다.
        Unsubscribe();
        battleManager.PlayerAttacked += HandlePlayerAttacked;
        battleManager.EnemyDamaged += HandleEnemyDamaged;
        battleManager.EnemyAttacked += HandleEnemyAttacked;
        battleManager.EnemySpawned += HandleEnemySpawned;
        battleManager.CombatStarted += HandleCombatStarted;
    }

    private void Unsubscribe()
    {
        if (battleManager == null) return;
        battleManager.PlayerAttacked -= HandlePlayerAttacked;
        battleManager.EnemyDamaged -= HandleEnemyDamaged;
        battleManager.EnemyAttacked -= HandleEnemyAttacked;
        battleManager.EnemySpawned -= HandleEnemySpawned;
        battleManager.CombatStarted -= HandleCombatStarted;
    }

    private void HandlePlayerAttacked()
    {
        if (isDead) return;
        TrySetTrigger(attackTrigger);
        if (attackAudioSource != null && swordSlashClip != null)
        attackAudioSource.PlayOneShot(swordSlashClip);
    }
    
    private void HandleEnemyDamaged(int damage, bool isCritical)
    {
        if (isDead || !isCritical) return;

        // 일반 공격 트리거가 대기 중이면 크리티컬 연출과 겹치지 않게 정리
        if (HasParameter(attackTrigger, AnimatorControllerParameterType.Trigger))
            spumAnimator.ResetTrigger(attackTrigger);

        TrySetTrigger(critAttackTrigger);
    }

    private void HandleEnemyAttacked()
{
    if (battleManager == null || isDead) return;

    if (battleManager.PlayerHp <= 0)
    {
        isDead = true;
        SetRunning(false);
        TrySetBool(idleBool, false);
        TrySetTrigger(deathTrigger);
    }
    else
    {
        if (skillManager == null || !skillManager.IsCastingSkill)   // 스킬 시전 중에는 피격 모션만 무시
        {
            TrySetTrigger(hitTrigger);
        }
    }
}


    private void HandleEnemySpawned(EnemySnapshot enemy)
    {
        if (spumAnimator == null) return;

        if (isDead)
        {
            spumAnimator.Rebind();
            spumAnimator.Update(0f);
            isDead = false;
        }

        SetRunning(runWhileApproaching);
    }

    private void HandleCombatStarted()
    {
        SetRunning(false); // 몬스터와 만났으므로 Run 종료, 다음 공격 이벤트에서 Attack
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
