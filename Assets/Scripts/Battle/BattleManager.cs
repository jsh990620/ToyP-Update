using System;
using System.Collections;
using UnityEngine;

// 기존 게임 데이터/전투 계산 + 연출할 시간을 주는 처치 후 재생성 대기.
// GameManager, StageManager 등 기존 16개 스크립트와 연동됩니다.
public class BattleManager : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float playerAttackInterval = 1.0f;
    [SerializeField, Min(0.1f)] private float enemyAttackInterval = 1.5f;
    [SerializeField, Min(0f)] private float respawnDelay = 0.65f;

    private PlayerStatsService stats;
    private StageManager stages;
    private CurrencyManager currency;
    private UpgradeManager upgrades;
    private EnemySnapshot enemy;
    private int enemyHp;
    private int playerHp;
    private float playerTimer;
    private float enemyTimer;
    private bool initialized;
    private bool waitingForRespawn;
    private bool combatActive;

    public bool IsCombatActive => combatActive;
    public int PlayerHp => playerHp;
    public int EnemyHp => enemyHp;
    public EnemySnapshot CurrentEnemy => enemy;
    public event Action Changed;
    public event Action CombatStarted; // 접근이 끝나서 실제 전투가 시작됨
    public event Action PlayerAttacked; // 플레이어가 몬스터를 때림
    public event Action EnemyAttacked;  // 몬스터가 플레이어를 때림
    public event Action<EnemySnapshot> EnemyKilled;
    public event Action<EnemySnapshot> EnemySpawned;

    public void Initialize(PlayerStatsService stats, StageManager stages,
        CurrencyManager currency, UpgradeManager upgrades)
    {
        if (initialized) return;

        this.stats = stats;
        this.stages = stages;
        this.currency = currency;
        this.upgrades = upgrades;
        stats.Changed += OnStatsChanged;

        playerHp = stats.Current.MaxHp;
        playerTimer = 0f;
        enemyTimer = 0f;
        waitingForRespawn = false;
        combatActive = false;
        initialized = true;
        SpawnEnemy();
    }

    private void Update()
    {
        if (!initialized || waitingForRespawn || !combatActive) return;

        playerTimer += Time.deltaTime;
        enemyTimer += Time.deltaTime;

        float effectiveAttackInterval = GetPlayerAttackInterval();
        if (playerTimer >= effectiveAttackInterval)
        {
            playerTimer -= effectiveAttackInterval;
            PlayerAttack();
        }
        // 플레이어가 방금 적을 죽였다면 더 이상 공격받지 않는다.
        if (!waitingForRespawn && enemyTimer >= enemyAttackInterval)
        {
            enemyTimer -= enemyAttackInterval;
            EnemyAttack();
        }
    }

    private void PlayerAttack()
    {
        if (enemy == null) return;

        enemyHp = Mathf.Max(0, enemyHp - Mathf.Max(1, stats.Current.Attack - enemy.Defense));
        PlayerAttacked?.Invoke();
        Changed?.Invoke();

        if (enemyHp > 0) return;

        waitingForRespawn = true;
        combatActive = false;
        EnemySnapshot defeated = enemy;
        currency.AddGold(defeated.GoldReward);
        currency.AddLamps(defeated.LampReward);
        upgrades.GrantExp(defeated.ExpReward);
        EnemyKilled?.Invoke(defeated);
        stages.OnEnemyDefeated(defeated);
        StartCoroutine(RespawnAfterDelay(false));
    }

    private void EnemyAttack()
    {
        if (enemy == null) return;

        playerHp = Mathf.Max(0, playerHp - Mathf.Max(1, enemy.Attack));
        EnemyAttacked?.Invoke();
        Changed?.Invoke();

        if (playerHp > 0) return;

        waitingForRespawn = true;
        combatActive = false;
        stages.OnPlayerDefeated(enemy);
        StartCoroutine(RespawnAfterDelay(true));
    }

    private IEnumerator RespawnAfterDelay(bool restorePlayerHp)
    {
        yield return new WaitForSeconds(respawnDelay);
        if (restorePlayerHp)
            playerHp = stats.Current.MaxHp;

        playerTimer = 0f;
        enemyTimer = 0f;
        waitingForRespawn = false;
        SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        combatActive = false; // 몬스터가 걸어올 때는 서로 공격하지 않음
        enemy = stages.CreateEnemy();
        enemyHp = enemy.MaxHp;
        enemyTimer = 0f;
        EnemySpawned?.Invoke(enemy);
        Changed?.Invoke();
    }

    // EnemyViewSpawner가 몬스터를 전투 위치까지 이동시켰을 때 호출.
    public void BeginCombat()
    {
        if (!initialized || waitingForRespawn || enemy == null || combatActive) return;

        combatActive = true;
        // 닿는 순간 첫 공격, 이후는 Inspector의 공격 간격대로 진행.
        playerTimer = GetPlayerAttackInterval();
        enemyTimer = 0f;
        CombatStarted?.Invoke();
        Changed?.Invoke();
    }

    public bool RequestBossChallenge()
    {
        if (!initialized || waitingForRespawn || !stages.RequestBossChallenge()) return false;
        playerTimer = 0f;
        enemyTimer = 0f;
        SpawnEnemy();
        return true;
    }

    // AttackSpeed 1.0은 기존 속도, 1.2는 같은 시간에 20% 더 자주 공격합니다.
    private float GetPlayerAttackInterval()
    {
        float speed = Mathf.Max(0.1f, stats.Current.AttackSpeed);
        return Mathf.Max(0.1f, playerAttackInterval / speed);
    }

    private void OnStatsChanged()
    {
        if (playerHp < 1 && !waitingForRespawn) playerHp = 1;
        playerHp = Mathf.Min(playerHp, stats.Current.MaxHp);
        Changed?.Invoke();
    }

    private void OnDestroy()
    {
        if (stats != null) stats.Changed -= OnStatsChanged;
    }
}
