using System;
using UnityEngine;

// 전투 '계산'만 수행. 애니메이션/프리팹 생성은 나중에 View 컴포넌트에 맡긴다.
public class BattleManager : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float playerAttackInterval = 1.0f;
    [SerializeField, Min(0.1f)] private float enemyAttackInterval = 1.5f;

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

    public int PlayerHp => playerHp;
    public int EnemyHp => enemyHp;
    public EnemySnapshot CurrentEnemy => enemy;
    public event Action Changed;
    public event Action PlayerAttacked;
    public event Action EnemyAttacked;
    public event Action<EnemySnapshot> EnemyKilled;
    public event Action<EnemySnapshot> EnemySpawned;

    public void Initialize(PlayerStatsService stats, StageManager stages,
        CurrencyManager currency, UpgradeManager upgrades)
    {
        this.stats = stats;
        this.stages = stages;
        this.currency = currency;
        this.upgrades = upgrades;
        stats.Changed += OnStatsChanged;

        playerHp = stats.Current.MaxHp;
        SpawnEnemy();
        initialized = true;
    }

    private void Update()
    {
        if (!initialized) return;
        playerTimer += Time.deltaTime;
        enemyTimer += Time.deltaTime;

        if (playerTimer >= playerAttackInterval)
        {
            playerTimer -= playerAttackInterval;
            PlayerAttack();
        }
        if (enemyTimer >= enemyAttackInterval)
        {
            enemyTimer -= enemyAttackInterval;
            EnemyAttack();
        }
    }

    private void PlayerAttack()
    {
        if (enemy == null) return;
        enemyHp -= Mathf.Max(1, stats.Current.Attack - enemy.Defense);
        PlayerAttacked?.Invoke();

        if (enemyHp <= 0)
        {
            currency.AddGold(enemy.GoldReward);
            currency.AddLamps(enemy.LampReward);
            upgrades.GrantExp(enemy.ExpReward);
            EnemyKilled?.Invoke(enemy);
            stages.OnEnemyDefeated(enemy);
            SpawnEnemy();
        }
        Changed?.Invoke();
    }

    private void EnemyAttack()
    {
        if (enemy == null) return;
        playerHp -= Mathf.Max(1, enemy.Attack);
        EnemyAttacked?.Invoke();
        if (playerHp <= 0)
        {
            stages.OnPlayerDefeated(enemy);
            playerHp = stats.Current.MaxHp;
            SpawnEnemy();
        }
        Changed?.Invoke();
    }

    private void SpawnEnemy()
    {
        enemy = stages.CreateEnemy();
        enemyHp = enemy.MaxHp;
        enemyTimer = 0f;
        EnemySpawned?.Invoke(enemy);
        Changed?.Invoke();
    }

    // 보스 재도전 버튼을 누르면 다음 적부터 보스가 등장한다.
    public bool RequestBossChallenge()
    {
        if (!stages.RequestBossChallenge()) return false;
        SpawnEnemy();
        return true;
    }

    private void OnStatsChanged()
    {
        // 장비/성장으로 최대 체력이 증가하면 그 차이만큼 현재 체력 증가
        if (playerHp < 1) playerHp = 1;
        playerHp = Mathf.Min(playerHp, stats.Current.MaxHp);
        Changed?.Invoke();
    }

    private void OnDestroy()
    {
        if (stats != null) stats.Changed -= OnStatsChanged;
    }
}
