using UnityEngine;

// 씬 안에 1개만 두는 구성 루트(Composition Root).
// 모든 시스템을 '소유/연결'하고, 게임 로직은 각 시스템에 위임한다.
public class GameManager : MonoBehaviour
{
    [SerializeField] private EquipmentCatalog equipmentCatalog;
    [SerializeField] private MonsterCatalog monsterCatalog;
    [SerializeField] private BattleManager battleManager;
    [SerializeField] private GameUIController gameUI;
    [SerializeField] private PlayerVisual playerVisual;

    [Header("게임 시작 시 활성화할 오브젝트")]
    [SerializeField] private GameObject gameRoot;
    [SerializeField] private GameObject gamePanel;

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
    public bool IsGameStarted => initialized;

    // 타이틀에서는 아무 게임 시스템도 초기화하지 않는다.
    // TitleManager의 START / CONTINUE 버튼에서만 호출한다.
    public bool TryStartGame(bool isNewGame)
    {
        if (initialized) return false;

        if (equipmentCatalog == null || monsterCatalog == null || battleManager == null ||
            gameRoot == null || gamePanel == null)
        {
            Debug.LogError("GameManager: Catalog, BattleManager, GameRoot, GamePanel을 연결하세요.");
            return false;
        }

        // GameManager는 비활성화할 게임 루트 밖에 둔다.
        if (transform.IsChildOf(gameRoot.transform) || transform.IsChildOf(gamePanel.transform))
        {
            Debug.LogError("GameManager는 GameRoot 및 GamePanel 밖에 배치하세요.");
            return false;
        }

        GameData data;
        if (isNewGame)
        {
            // 레벨 1, Stage 1, 램프 10개, 빈 인벤토리 등 GameData 기본값 사용.
            data = SaveManager.CreateNewGame();
        }
        else if (!SaveManager.TryLoad(out data))
        {
            // 저장 파일이 없거나 손상된 경우 신규 데이터로 덮어쓰지 않는다.
            return false;
        }

        if (monsterCatalog.GetStageDefinition(data.currentStage) == null)
        {
            Debug.LogError($"GameManager: MonsterCatalog에 Stage {data.currentStage} 데이터가 없습니다.");
            return false;
        }

        Data = data;
        Currency = new CurrencyManager(Data);
        Equipment = new EquipmentManager(Data, Currency, equipmentCatalog);
        Upgrades = new UpgradeManager(Data, Currency);
        Stats = new PlayerStatsService(Data, Equipment, Upgrades);
        Stages = new StageManager(Data, monsterCatalog);
        IdleRewards = new IdleRewardManager(Data, Currency, monsterCatalog);

        // 이어하기만 이전 저장 시점부터의 오프라인 보상을 지급한다.
        if (!isNewGame)
        {
            long gold = IdleRewards.ClaimOfflineGold();
            if (gold > 0) Debug.Log($"오프라인 골드 +{gold}");
        }

        // 첫 몬스터 데이터를 먼저 준비한다.
        // EnemyViewSpawner.Start()는 CurrentEnemy를 읽어 첫 몬스터를 표시한다.
        battleManager.Initialize(Stats, Stages, Currency, Upgrades);

        // 각 오브젝트의 Awake/OnEnable/Start가 게임 데이터를 참조할 수 있게 한다.
        gameRoot.SetActive(true);
        gamePanel.SetActive(true);
        if (playerVisual != null) playerVisual.InitializeEquipment(Equipment);
        else Debug.LogWarning("GameManager: Player Visual을 연결하면 장비 외형이 적용됩니다.", this);
        if (gameUI != null) gameUI.Initialize(this);

        autoSaveTimer = 0f;
        initialized = true;
        SaveNow(); // 신규 진행 저장 및 오프라인 보상 중복 지급 방지
        return true;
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
