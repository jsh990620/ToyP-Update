using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 연결하지 않은 TMP/Button은 무시하므로 UI를 점진적으로 추가할 수 있다.
public class GameUIController : MonoBehaviour
{
    [Header("Text")]
    [SerializeField] private TextMeshProUGUI currencyText;
    [SerializeField] private TextMeshProUGUI stageText;
    [SerializeField] private TextMeshProUGUI battleText;
    [SerializeField] private TextMeshProUGUI statsText;
    [SerializeField] private TextMeshProUGUI equipmentText;
    [SerializeField] private TextMeshProUGUI upgradeText;
    [SerializeField] private TextMeshProUGUI logText;

    [Header("Buttons")]
    [SerializeField] private Button drawButton;
    [SerializeField] private Button equipButton;
    [SerializeField] private Button sellButton;
    [SerializeField] private Button attackUpgradeButton;
    [SerializeField] private Button hpUpgradeButton;
    [SerializeField] private Button bossButton;

    [Header("Equipment")]
    [SerializeField] private bool autoEquipOnDraw = true;
    [SerializeField] private Button previousItemButton;
    [SerializeField] private Button nextItemButton;

    private GameManager game;
    private EquipmentInstance selectedEquipment;

    public void Initialize(GameManager gameManager)
    {
        game = gameManager;
        if (game.Equipment.Inventory.Count > 0)
            selectedEquipment = game.Equipment.Inventory[game.Equipment.Inventory.Count - 1];
        if (previousItemButton != null) previousItemButton.onClick.AddListener(PreviousItem);
        if (nextItemButton != null) nextItemButton.onClick.AddListener(NextItem);
        if (drawButton != null) drawButton.onClick.AddListener(Draw);
        if (equipButton != null) equipButton.onClick.AddListener(Equip);
        if (sellButton != null) sellButton.onClick.AddListener(Sell);
        if (attackUpgradeButton != null) attackUpgradeButton.onClick.AddListener(UpgradeAttack);
        if (hpUpgradeButton != null) hpUpgradeButton.onClick.AddListener(UpgradeHp);
        if (bossButton != null) bossButton.onClick.AddListener(ChallengeBoss);

        game.Currency.Changed += Refresh;
        game.Equipment.Changed += Refresh;
        game.Upgrades.Changed += Refresh;
        game.Stages.Changed += Refresh;
        game.Stats.Changed += Refresh;
        game.Battle.Changed += Refresh;
        Refresh();
    }

    private void Draw()
    {
        EquipmentInstance item;
        if (!game.Equipment.TryDraw(out item, autoEquipOnDraw))
        {
            Log("램프 부족 / 인벤토리 가득 참 / 장비 등급 설정 오류");
            return;
        }
        selectedEquipment = item;
        Log(item.isEquipped ? "뽑은 장비를 장착했습니다." : "장비 뽑기 성공! 장착 또는 판매하세요.");
        Refresh();
    }

    private void PreviousItem() => SelectRelative(-1);
    private void NextItem() => SelectRelative(1);

    private void SelectRelative(int direction)
    {
        var items = game.Equipment.Inventory;
        if (items.Count == 0) selectedEquipment = null;
        else
        {
            int index = 0;
            while (index < items.Count && items[index] != selectedEquipment) index++;
            selectedEquipment = items[(index + direction + items.Count) % items.Count];
        }
        Refresh();
    }

    private void Equip()
    {
        if (selectedEquipment == null) return;
        Log(game.Equipment.TryEquip(selectedEquipment.instanceId) ? "장착 완료" : "장착 실패");
        Refresh();
    }

    private void Sell()
    {
        if (selectedEquipment == null) return;
        if (game.Equipment.TrySell(selectedEquipment.instanceId))
        {
            var items = game.Equipment.Inventory;
            selectedEquipment = items.Count > 0 ? items[items.Count - 1] : null;
            Log("판매 완료");
        }
        else Log("장착 중인 장비는 판매할 수 없습니다.");
        Refresh();
    }

    private void UpgradeAttack()
    {
        Log(game.Upgrades.TryUpgradeAttack() ? "공격 강화 성공" : "골드가 부족합니다.");
        Refresh();
    }

    private void UpgradeHp()
    {
        Log(game.Upgrades.TryUpgradeHp() ? "체력 강화 성공" : "골드가 부족합니다.");
        Refresh();
    }

    private void ChallengeBoss()
    {
        Log(game.Battle.RequestBossChallenge() ? "보스 재도전!" : "보스 도전 조건을 확인하세요.");
        Refresh();
    }

    private void Refresh()
    {
        if (game == null) return;

        if (currencyText != null)
            currencyText.text = $"GOLD {game.Currency.Gold:N0}   LAMP {game.Currency.Lamps:N0}";
        if (stageText != null)
            stageText.text = $"STAGE {game.Stages.CurrentStage}   {game.Stages.KillCount}/{game.Stages.RequiredKills}"
                + (game.Stages.BossUnlocked ? "  BOSS READY" : "");
        if (battleText != null && game.Battle.CurrentEnemy != null)
            battleText.text = $"플레이어 HP {game.Battle.PlayerHp}/{game.Stats.Current.MaxHp}\n"
                + $"{game.Battle.CurrentEnemy.Name} HP {game.Battle.EnemyHp}/{game.Battle.CurrentEnemy.MaxHp}";
        if (statsText != null)
            statsText.text = $"Lv.{game.Upgrades.Level} ATK {game.Stats.Current.Attack} "
                + $"HP {game.Stats.Current.MaxHp} EXP {game.Upgrades.Exp}/{game.Upgrades.GetExpRequired()}";
        if (upgradeText != null)
            upgradeText.text = $"공격 강화 {game.Upgrades.GetAttackUpgradeCost()}G / "
                + $"체력 강화 {game.Upgrades.GetHpUpgradeCost()}G";
        if (equipmentText != null)
        {
            EquipmentDefinition definition = game.Equipment.GetDefinition(selectedEquipment);
            if (definition == null)
            {
                equipmentText.text = "장비를 뽑아보세요.";
            }
            else
            {
                EquipmentInstance equipped = game.Equipment.GetEquipped(definition.slot);
                int oldAttack = equipped == null ? 0 : equipped.bonusAttack;
                int oldHp = equipped == null ? 0 : equipped.bonusHp;
                equipmentText.text = $"[{definition.rarity}] {definition.displayName}\n"
                    + $"공격 +{selectedEquipment.bonusAttack}, 체력 +{selectedEquipment.bonusHp}\n"
                    + $"현재 장착 대비 공격 {selectedEquipment.bonusAttack - oldAttack:+#;-#;0}, "
                    + $"체력 {selectedEquipment.bonusHp - oldHp:+#;-#;0}"
                    + (selectedEquipment.isEquipped ? " (장착 중)" : "");
            }
        }

        if (previousItemButton != null) previousItemButton.interactable = game.Equipment.Inventory.Count > 1;
        if (nextItemButton != null) nextItemButton.interactable = game.Equipment.Inventory.Count > 1;
        if (drawButton != null)
            drawButton.interactable = game.Currency.Lamps > 0 && game.Equipment.Inventory.Count < EquipmentManager.InventoryCapacity;
        if (equipButton != null)
            equipButton.interactable = selectedEquipment != null && !selectedEquipment.isEquipped;
        if (sellButton != null)
            sellButton.interactable = selectedEquipment != null && !selectedEquipment.isEquipped;
        if (bossButton != null)
            bossButton.interactable = game.Stages.BossUnlocked && !game.Stages.BossChallengeRequested;
    }

    private void Log(string message)
    {
        if (logText != null) logText.text = message;
        Debug.Log(message);
    }

    private void OnDestroy()
    {
        if (game == null) return;
        if (previousItemButton != null) previousItemButton.onClick.RemoveListener(PreviousItem);
        if (nextItemButton != null) nextItemButton.onClick.RemoveListener(NextItem);
        game.Currency.Changed -= Refresh;
        game.Equipment.Changed -= Refresh;
        game.Upgrades.Changed -= Refresh;
        game.Stages.Changed -= Refresh;
        game.Stats.Changed -= Refresh;
        game.Battle.Changed -= Refresh;

        if (drawButton != null) drawButton.onClick.RemoveListener(Draw);
        if (equipButton != null) equipButton.onClick.RemoveListener(Equip);
        if (sellButton != null) sellButton.onClick.RemoveListener(Sell);
        if (attackUpgradeButton != null) attackUpgradeButton.onClick.RemoveListener(UpgradeAttack);
        if (hpUpgradeButton != null) hpUpgradeButton.onClick.RemoveListener(UpgradeHp);
        if (bossButton != null) bossButton.onClick.RemoveListener(ChallengeBoss);
    }
}
