using UnityEngine;

// 씬 안에 1개만 두는 구성 루트(Composition Root).
// 모든 시스템을 '소유/연결'하고, 게임 로직은 각 시스템에 위임한다.
public class GameManager : MonoBehaviour
{
    [SerializeField] private EquipmentCatalog equipmentCatalog;
    [SerializeField] private MonsterCatalog monsterCatalog;
    [SerializeField] private BattleManager battleManager;
    [SerializeField] private GameUIController gameUI;

    public GameData Data { get; private set; }
    public CurrencyManager Currency { get; private set; }
    public EquipmentManager Equipment { get; private set; }
    public UpgradeManager Upgrades { get; private set; }
    public PlayerStatsService Stats { get; private set; }
    public StageManager Stages { get; private set; }
    public IdleRewardManager IdleRewards { get; private set; }
    public BattleManager Battle => battleManager;

    private float autoSaveTimer;
    private bool initialized;

    private void Awake()
    {
        Debug.Log(Application.persistentDataPath);
        if (equipmentCatalog == null || monsterCatalog == null || battleManager == null)
        {
            Debug.LogError("GameManager: EquipmentCatalog / MonsterCatalog / BattleManager를 Inspector에 연결하세요.");
            enabled = false;
            return;
        }

        Data = SaveManager.Load();
        if (monsterCatalog.GetStageDefinition(Mathf.Max(1, Data.currentStage)) == null)
        {
            Debug.LogError("GameManager: MonsterCatalog에 Stage 1부터 스테이지 데이터를 등록하세요.");
            enabled = false;
            return;
        }
        Currency = new CurrencyManager(Data);
        Equipment = new EquipmentManager(Data, Currency, equipmentCatalog);
        Upgrades = new UpgradeManager(Data, Currency);
        Stats = new PlayerStatsService(Data, Equipment, Upgrades);
        Stages = new StageManager(Data, monsterCatalog);
        IdleRewards = new IdleRewardManager(Data, Currency);

        long gold = IdleRewards.ClaimOfflineGold();
        Debug.Log(Application.persistentDataPath);
        if (gold > 0) Debug.Log($"오프라인 골드 +{gold}");

        battleManager.Initialize(Stats, Stages, Currency, Upgrades);
        if (gameUI != null) gameUI.Initialize(this);
        initialized = true;
        SaveNow(); // 오프라인 보상 중복 지급 방지
    }

    private void Update()
    {
        if (!initialized) return;
        autoSaveTimer += Time.unscaledDeltaTime;
        if (autoSaveTimer >= 30f)
        {
            autoSaveTimer = 0f;
            SaveNow();
        }
    }

    private void OnApplicationPause(bool paused)
    {
        if (!initialized) return;
        if (paused) SaveNow();
        else
        {
            long gold = IdleRewards.ClaimOfflineGold();
            if (gold > 0) Debug.Log($"백그라운드 방치 골드 +{gold}");
            SaveNow();
        }
    }

    private void OnApplicationQuit() { SaveNow(); }

    public void SaveNow()
    {
        if (initialized) SaveManager.Save(Data);
    }
}
