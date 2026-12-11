using System;
using System.Collections;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float playerAttackInterval = 1.0f;
    [SerializeField, Min(0.1f)] private float enemyAttackInterval = 1.5f;
    [SerializeField, Min(0f)] private float respawnDelay = 0.65f;
    [SerializeField] private BackgroundManager backgroundManager;
    [SerializeField] private SkillManager skillManager;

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

    // - 테스트 코드 - 
    public UpgradeManager Upgrades => upgrades;
    public CurrencyManager Currency => currency;
    //

    public bool IsCombatActive => combatActive;
    public int PlayerHp => playerHp;
    public int EnemyHp => enemyHp;
    public EnemySnapshot CurrentEnemy => enemy;
    public event Action Changed;
    public event Action CombatStarted;
    public event Action PlayerAttacked;
    public event Action EnemyAttacked;
    public event Action<int> PlayerDamaged;
    public event Action<EnemySnapshot> EnemyKilled;
    public event Action<EnemySnapshot> EnemySpawned;
    public event Action<int, bool> EnemyDamaged;

    public void Initialize(PlayerStatsService stats, StageManager stages,
        CurrencyManager currency, UpgradeManager upgrades)
    {
        if (initialized) return;

        this.stats = stats;
        this.stages = stages;
        this.currency = currency;
        this.upgrades = upgrades;
        stats.Changed += OnStatsChanged;

        if (backgroundManager == null)
            backgroundManager = FindFirstObjectByType<BackgroundManager>();
        if (skillManager == null)
            skillManager = FindFirstObjectByType<SkillManager>();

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

        bool isCastingSkill = (skillManager != null && skillManager.IsCastingSkill);

        if (!isCastingSkill)
        {
            playerTimer += Time.deltaTime;
        }
        enemyTimer += Time.deltaTime;

        float effectiveAttackInterval = GetPlayerAttackInterval();
        if (!isCastingSkill && playerTimer >= effectiveAttackInterval)
        {
            playerTimer -= effectiveAttackInterval;
            PlayerAttack();
        }
        if (!waitingForRespawn && enemyTimer >= enemyAttackInterval)
        {
            enemyTimer -= enemyAttackInterval;
            EnemyAttack();
        }
    }

    private void PlayerAttack()
    {
        if (enemy == null) return;
        PlayerStats currentStats = stats.Current;
        int finalDamage = CalculateBasicAttackDamage(currentStats, out bool isCritical);
        ApplyDamageToEnemy(finalDamage, isCritical);
    }

    public void ApplySkillDamage(int rawDamage, bool triggerAttackEvent = true)
    {
        if (!initialized || waitingForRespawn || !combatActive || enemy == null) return;
        ApplyDamageToEnemy(rawDamage, false, triggerAttackEvent);
    }

    public int CurrentAttack => stats != null ? stats.Current.Attack : 1;

    public void HealPlayer(float healRatio)
    {
        if (!initialized || waitingForRespawn || stats == null) return;

        int healAmount = Mathf.Max(1, Mathf.RoundToInt(stats.Current.MaxHp * healRatio));
        playerHp = Mathf.Min(stats.Current.MaxHp, playerHp + healAmount);
        Changed?.Invoke();
    }

    private void ApplyDamageToEnemy(int rawDamage, bool isCritical = false, bool triggerAttackEvent = true)
    {
        if (enemy == null) return;

        int dealtDamage = Mathf.Max(1, rawDamage - enemy.Defense);
        enemyHp = Mathf.Max(0, enemyHp - Mathf.Max(1, rawDamage - enemy.Defense));

        if (triggerAttackEvent)
        {
            PlayerAttacked?.Invoke();
        }
        EnemyDamaged?.Invoke(dealtDamage, isCritical);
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

        float delay = respawnDelay;

        if (backgroundManager != null && backgroundManager.TryStartStageTransition())
        {
            delay = Mathf.Max(respawnDelay, backgroundManager.GetBlackoutReadyDelay());
        }

        StartCoroutine(RespawnAfterDelay(false, delay));
    }

    private int CalculateBasicAttackDamage(PlayerStats currentStats, out bool isCritical)
    {
        int baseDamage = Mathf.Max(0, currentStats.Attack);
        isCritical = UnityEngine.Random.Range(0f, 100f) < currentStats.CritChance;

        if (!isCritical)
            return baseDamage;

        float critDamage = baseDamage * currentStats.CritDamage;
        return Mathf.Max(1, Mathf.RoundToInt(critDamage));
    }

    private void EnemyAttack()
    {
        if (enemy == null) return;

        int damage = Mathf.Min(playerHp, Mathf.Max(1, enemy.Attack));
        playerHp -= damage;
        EnemyAttacked?.Invoke();
        if (damage > 0) PlayerDamaged?.Invoke(damage);
        Changed?.Invoke();

        if (playerHp > 0) return;

        waitingForRespawn = true;
        combatActive = false;
        stages.OnPlayerDefeated(enemy);
        StartCoroutine(RespawnAfterDelay(true, respawnDelay));
    }

    private IEnumerator RespawnAfterDelay(bool restorePlayerHp, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (restorePlayerHp)
            playerHp = stats.Current.MaxHp;

        playerTimer = 0f;
        enemyTimer = 0f;
        waitingForRespawn = false;
        SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        combatActive = false;
        enemy = stages.CreateEnemy();
        enemyHp = enemy.MaxHp;
        enemyTimer = 0f;
        EnemySpawned?.Invoke(enemy);
        Changed?.Invoke();
    }

    public void BeginCombat()
    {
        if (!initialized || waitingForRespawn || enemy == null || combatActive) return;

        combatActive = true;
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