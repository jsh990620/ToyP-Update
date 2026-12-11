using UnityEngine;
using UnityEngine.Pool;

// 스테이지 선택은 StageManager, 피해 계산은 BattleManager.
// 여기서는 몬스터 프리팹의 접근 이동과 연출만 담당합니다.
[DisallowMultipleComponent]
public class EnemyViewSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager game;
    [SerializeField] private Transform spawnPoint; // 왼쪽, 화면 바깥이어도 됨
    [SerializeField] private Transform stopPoint;  // 플레이어 앞 전투 위치

    [Header("Approach")]
    [SerializeField, Min(0.01f)] private float moveSpeed = 2.5f;
    [SerializeField, Min(0.001f)] private float arriveDistance = 0.02f;

    [Header("Damage Text")]
    [SerializeField] private DamagePopupText damagePopupPrefab;
    [SerializeField] private Vector3 damageTextOffset = new Vector3(0f, 0.8f, 0f);

    [Header("Hit Effects")]
    [SerializeField] private ParticleSystem critHitEffectPrefab;
    [SerializeField] private Vector3 hitEffectOffset = new Vector3(0f, 0.5f, 0f);

    private GameObject currentEnemyObject;
    private MonsterAnimator currentAnimator;
    private bool approaching;
    private BattleManager battle;
    private ObjectPool<DamagePopupText> damagePopups;
    private ObjectPool<AutoDestroyEffect> criticalEffects;

    private void Start()
    {
        if (game == null || game.Battle == null || spawnPoint == null || stopPoint == null)
        {
            Debug.LogError("EnemyViewSpawner: Game / Spawn Point / Stop Point를 Inspector에 연결하세요.", this);
            enabled = false;
            return;
        }

        CreateFeedbackPools();
        battle = game.Battle;
        battle.EnemySpawned += OnEnemySpawned;
        battle.PlayerAttacked += OnPlayerAttacked;
        battle.EnemyAttacked += OnEnemyAttacked;
        battle.EnemyKilled += OnEnemyKilled;
        battle.EnemyDamaged += OnEnemyDamaged;

        // GameManager.Awake에서 이미 생성된 첫 몬스터도 화면에 표시.
        if (battle.CurrentEnemy != null) OnEnemySpawned(battle.CurrentEnemy);
    }

    private void Update()
    {
        if (!approaching || currentEnemyObject == null || stopPoint == null) return;

        Transform enemyTransform = currentEnemyObject.transform;
        enemyTransform.position = Vector3.MoveTowards(
            enemyTransform.position,
            stopPoint.position,
            moveSpeed * Time.deltaTime);

        if (Vector3.Distance(enemyTransform.position, stopPoint.position) > arriveDistance)
            return;

        enemyTransform.position = stopPoint.position;
        approaching = false;
        currentAnimator?.Moving(false);
        battle.BeginCombat(); // 이때부터 자동 공격 타이머 작동
    }

    private void OnEnemySpawned(EnemySnapshot enemy)
    {
        approaching = false;
        if (currentEnemyObject != null) Destroy(currentEnemyObject);
        currentEnemyObject = null;
        currentAnimator = null;

        if (enemy == null || enemy.Definition == null || enemy.Definition.prefab == null)
        {
            Debug.LogError("몬스터 Definition의 Prefab이 비었습니다. 접근/전투가 시작되지 않습니다.", this);
            return;
        }

        currentEnemyObject = Instantiate(
            enemy.Definition.prefab, spawnPoint.position, spawnPoint.rotation, transform);
        currentAnimator = currentEnemyObject.GetComponentInChildren<MonsterAnimator>(true);
        currentAnimator?.Moving(false);

        MonsterWorldHpUI healthUI = currentEnemyObject.GetComponentInChildren<MonsterWorldHpUI>(true);
        if (healthUI != null) healthUI.Initialize(battle, enemy);
        else Debug.LogWarning($"{enemy.Name}: 프리팹에 MonsterWorldHpUI가 없습니다.", currentEnemyObject);

        approaching = true;
    }

    private void OnEnemyDamaged(int damage, bool isCritical)
    {
        if (!isActiveAndEnabled) return;

        Vector3 basePos = currentEnemyObject != null
                ? currentEnemyObject.transform.position
                : stopPoint.position;

        if (isCritical && criticalEffects != null)
            criticalEffects.Get().Play(basePos + hitEffectOffset);

        if (damagePopups == null) return;

        float randomX = UnityEngine.Random.Range(-0.2f, 0.2f);
        Vector3 spawnPos = basePos + damageTextOffset + new Vector3(randomX, 0f, 0f);
        damagePopups.Get().Play(spawnPos, damage, isCritical);
    }

    private void CreateFeedbackPools()
    {
        if (damagePopupPrefab != null)
        {
            damagePopups = new ObjectPool<DamagePopupText>(
                createFunc: () =>
                {
                    DamagePopupText popup = Instantiate(damagePopupPrefab, transform);
                    popup.gameObject.SetActive(false);
                    popup.BindPool(damagePopups);
                    return popup;
                },
                actionOnGet: popup => popup.ResetForReuse(),
                actionOnRelease: popup => popup.gameObject.SetActive(false),
                actionOnDestroy: popup => Destroy(popup.gameObject),
                maxSize: int.MaxValue);
        }

        if (critHitEffectPrefab != null)
        {
            criticalEffects = new ObjectPool<AutoDestroyEffect>(
                createFunc: () =>
                {
                    ParticleSystem particles = Instantiate(critHitEffectPrefab, transform);
                    particles.gameObject.SetActive(false);
                    AutoDestroyEffect effect = particles.GetComponent<AutoDestroyEffect>();
                    if (effect == null) effect = particles.gameObject.AddComponent<AutoDestroyEffect>();
                    effect.BindPool(criticalEffects);
                    return effect;
                },
                actionOnGet: effect => effect.ResetForReuse(),
                actionOnRelease: effect =>
                {
                    effect.ResetForReuse();
                    effect.gameObject.SetActive(false);
                },
                actionOnDestroy: effect => Destroy(effect.gameObject),
                maxSize: int.MaxValue);
        }
    }

    private void OnPlayerAttacked() => currentAnimator?.Hit();
    private void OnEnemyAttacked() => currentAnimator?.Attack();
    private void OnEnemyKilled(EnemySnapshot enemy)
    {
        approaching = false;
        currentAnimator?.Dead();
    }

    private void OnDestroy()
    {
        damagePopups?.Dispose();
        criticalEffects?.Dispose();
        if (battle == null) return;
        battle.EnemySpawned -= OnEnemySpawned;
        battle.PlayerAttacked -= OnPlayerAttacked;
        battle.EnemyAttacked -= OnEnemyAttacked;
        battle.EnemyKilled -= OnEnemyKilled;
        battle.EnemyDamaged -= OnEnemyDamaged;
    }
}
