using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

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

    private void Update()
    {
        bool pressedSpace = false;

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            pressedSpace = true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.Space))
            pressedSpace = true;
#endif

        if (pressedSpace)
        {
            ApplyTestCheat();
        }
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