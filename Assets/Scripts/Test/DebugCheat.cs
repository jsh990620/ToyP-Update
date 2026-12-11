using UnityEngine;
using UnityEngine.InputSystem;

public class DebugCheat : MonoBehaviour
{
    [SerializeField] private BattleManager battleManager;

    [Header("치트 설정")]
    [SerializeField] private int targetLevel = 9;
    [SerializeField] private long bonusGold = 50000L;

    private void Awake()
    {
        if (battleManager == null)
            battleManager = FindFirstObjectByType<BattleManager>();
    }

    private readonly InputAction applyTestCheatAction =
        new InputAction("ApplyTestCheat", InputActionType.Button, "<Keyboard>/space");

    private void OnEnable() => applyTestCheatAction.Enable();
    private void OnDisable() => applyTestCheatAction.Disable();
    private void OnDestroy() => applyTestCheatAction.Dispose();

    private void Update()
    {
        if (applyTestCheatAction.WasPressedThisFrame())
            ApplyTestCheat();
    }

    [ContextMenu("테스트 치트 즉시 실행 (Lv.9 + 5만 골드)")]
    public void ApplyTestCheat()
    {
        if (battleManager == null)
            battleManager = FindFirstObjectByType<BattleManager>();

        if (battleManager == null)
        {
            Debug.LogWarning("[DebugCheat] BattleManager를 찾지 못했습니다.");
            return;
        }

        if (battleManager.Currency != null)
        {
            battleManager.Currency.AddGold(bonusGold);
        }

        if (battleManager.Upgrades != null)
        {
            while (battleManager.Upgrades.Level < targetLevel)
            {
                long needed = battleManager.Upgrades.GetExpRequired();
                battleManager.Upgrades.GrantExp(needed);
            }
        }

        Debug.Log($"[테스트 치트] 현재 레벨: Lv.{battleManager.Upgrades?.Level}, 골드 +{bonusGold}G 지급 완료");
    }
}