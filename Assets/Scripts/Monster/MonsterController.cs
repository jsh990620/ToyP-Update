using UnityEngine;

public enum MonsterStates
{
    Idle,
    Attack,
    Hit,
    Dead
}

[RequireComponent(typeof(MonsterStatus))]
[RequireComponent(typeof(MonsterAnimator))]
[RequireComponent(typeof(MonsterCombat))]
public class MonsterController : MonoBehaviour
{
    [Header("Timings")]
    [SerializeField] private float hitDuration = 0.35f;   // Hit 모션 복귀 시간

    private MonsterStatus status;
    private MonsterAnimator animator;
    private MonsterCombat combat;

    private MonsterStates currentState;
    private float stateTimer;
    private float attackTimer;

    public MonsterStates CurrentState => currentState;

    private void Awake()
    {
        status = GetComponent<MonsterStatus>();
        animator = GetComponent<MonsterAnimator>();
        combat = GetComponent<MonsterCombat>();
    }

    private void Start()
    {
        status.Initialize();
        combat.Initialize();
        ChangeState(MonsterStates.Idle);
    }

    private void Update()
    {
        if (currentState == MonsterStates.Dead)
            return;

        stateTimer += Time.deltaTime;
        bool inRange = combat.isTargetInRange(status.AttackRange);

        switch (currentState)
        {
            case MonsterStates.Idle:
                if (inRange)
                {
                    ChangeState(MonsterStates.Attack);
                }
                break;

            case MonsterStates.Attack:
                if (!inRange)
                {
                    ChangeState(MonsterStates.Idle);
                    return;
                }

                attackTimer += Time.deltaTime;
                if (attackTimer >= status.AttackCooldown)
                {
                    attackTimer = 0f;
                    animator.Attack();
                    combat.DealDamage(status.AttackDamage);
                }
                break;

            case MonsterStates.Hit:
                if (stateTimer >= hitDuration)
                {
                    ChangeState(inRange ? MonsterStates.Attack : MonsterStates.Idle);
                }
                break;
        }
    }

    public void ChangeState(MonsterStates newState)
    {
        if (currentState == MonsterStates.Dead)
            return;

        if (currentState == MonsterStates.Idle)
        {
            animator.Idle(false);
        }

        currentState = newState;
        stateTimer = 0f;

        switch (currentState)
        {
            case MonsterStates.Idle:
                animator.Idle(true);
                break;

            case MonsterStates.Attack:
                attackTimer = 0f;
                animator.Attack();
                break;

            case MonsterStates.Hit:
                animator.Hit();
                break;

            case MonsterStates.Dead:
                animator.Dead();
                HandleDeath();
                break;
        }
    }

    public void TakeDamage(float damage)
    {
        if (currentState == MonsterStates.Dead)
            return;

        status.TakeDamage(damage);

        if (status.isDead)
        {
            ChangeState(MonsterStates.Dead);
        }
        else
        {
            ChangeState(MonsterStates.Hit);
        }
    }

    public void OnAttackHitFrame()
    {
        if (currentState != MonsterStates.Attack)
            return;

        if (!combat.isTargetInRange(status.AttackRange))
            return;
        combat.DealDamage(status.AttackDamage);
    }

    private void HandleDeath()
    {
        if (TryGetComponent(out Collider2D col2D))
        {
            col2D.enabled = false;
            Destroy(gameObject, 2f);
        }
    }
}