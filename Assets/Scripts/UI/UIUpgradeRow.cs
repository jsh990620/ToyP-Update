using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 강화 행 하나의 버튼, 현재->다음 수치, 비용을 관리합니다.
[DisallowMultipleComponent]
public class UIUpgradeRow : MonoBehaviour
{
    public enum UpgradeType { Attack, Hp, AttackSpeed }

    [Header("어떤 능력치를 강화할지")]
    [SerializeField] private UpgradeType upgradeType;

    [Header("AttackRow / HealthRow / SpeedRow의 자식 UI")]
    [SerializeField] private TMP_Text statValue;
    [SerializeField] private TMP_Text costText;
    [SerializeField] private Button upgradeButton;

    private GameManager game;
    private bool initialized;

    public void Initialize(GameManager gameManager)
    {
        if (initialized) return;
        game = gameManager;
        if (game == null || upgradeButton == null || statValue == null || costText == null)
        {
            Debug.LogError($"UIUpgradeRow({name}): StatValue/CostText/UpgradeButton 연결을 확인하세요.", this);
            enabled = false;
            return;
        }

        if (!CanUseGame())
        {
            upgradeButton.interactable = false;
            return;
        }

        upgradeButton.onClick.AddListener(Upgrade);
        initialized = true;
        Refresh();
    }

    private bool CanUseGame()
    {
        return game != null && game.IsGameStarted &&
               game.Stats != null && game.Upgrades != null && game.Currency != null;
    }

    private void Update()
    {
        if (!initialized && CanUseGame())
            Initialize(game);
    }

    public void Refresh()
    {
        if (!initialized || !CanUseGame()) return;

        PlayerStats stats = game.Stats.Current;
        long cost;
        switch (upgradeType)
        {
            case UpgradeType.Attack:
                statValue.text = $"{stats.Attack:N0} → {stats.Attack + PlayerStatsService.AttackGainPerUpgrade:N0}";
                cost = game.Upgrades.GetAttackUpgradeCost();
                break;

            case UpgradeType.Hp:
                statValue.text = $"{stats.MaxHp:N0} → {stats.MaxHp + PlayerStatsService.HpGainPerUpgrade:N0}";
                cost = game.Upgrades.GetHpUpgradeCost();
                break;

            default: // AttackSpeed: 1.00 배율 -> 1.05 배율
                statValue.text = $"{stats.AttackSpeed:F2} → {stats.AttackSpeed + PlayerStatsService.AttackSpeedGainPerUpgrade:F2}";
                cost = game.Upgrades.GetAttackSpeedUpgradeCost();
                break;
        }

        costText.text = $"{cost:N0} G";
        upgradeButton.interactable = game.Currency.Gold >= cost;
    }

    private void Upgrade()
    {
        if (!initialized || !CanUseGame()) return;

        bool success;
        switch (upgradeType)
        {
            case UpgradeType.Attack:
                success = game.Upgrades.TryUpgradeAttack();
                break;
            case UpgradeType.Hp:
                success = game.Upgrades.TryUpgradeHp();
                break;
            default:
                success = game.Upgrades.TryUpgradeAttackSpeed();
                break;
        }

        if (success)
        {
            game.SaveNow(); // 골드 차감과 강화 레벨을 함께 저장
            Refresh();
        }
    }

    private void OnDestroy()
    {
        if (upgradeButton != null) upgradeButton.onClick.RemoveListener(Upgrade);
    }
}
