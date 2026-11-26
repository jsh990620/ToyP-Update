using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 강화 행 하나의 버튼, 현재->다음 수치, 비용을 관리합니다.
[DisallowMultipleComponent]
public class UIUpgradeRow : MonoBehaviour
{
    public enum UpgradeType { Attack, Hp, AttackSpeed, CritChance, CritDamage }

    [Header("어떤 능력치를 강화할지")]
    [SerializeField] private UpgradeType upgradeType;

    [Header("AttackRow / HealthRow / SpeedRow / CritChanceRow / CritDamageRow의 자식 UI")]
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

            case UpgradeType.AttackSpeed:
                float currentSpeed = stats.AttackSpeed;
                if (currentSpeed >= PlayerStatsService.MaxAttackSpeed - 0.0001f)
                {
                    statValue.text = $"{PlayerStatsService.MaxAttackSpeed:F2} (MAX)";
                    costText.text = "MAX";
                    upgradeButton.interactable = false;
                    return;
                }

                float nextSpeed = Mathf.Min(
                    PlayerStatsService.MaxAttackSpeed,
                    currentSpeed + PlayerStatsService.AttackSpeedGainPerUpgrade
                );
                statValue.text = $"{currentSpeed:F2} → {nextSpeed:F2}";
                cost = game.Upgrades.GetAttackSpeedUpgradeCost();
                break;

            case UpgradeType.CritChance:
                float currentChance = stats.CritChance;
                if (currentChance >= PlayerStatsService.MaxCritChance)
                {
                    statValue.text = $"{PlayerStatsService.MaxCritChance:F1}% (MAX)";
                    costText.text = "MAX";
                    upgradeButton.interactable = false;
                    return;
                }

                float nextChance = Mathf.Min(
                    PlayerStatsService.MaxCritChance,
                    currentChance + PlayerStatsService.CritChanceGainPerUpgrade
                );
                statValue.text = $"{currentChance:F1}% → {nextChance:F1}%";
                cost = game.Upgrades.GetCritChanceUpgradeCost();
                break;

            case UpgradeType.CritDamage: // 배율을 %로 표기하는 경우 예시 (예: 1.5f -> 150%)
                float currentDamagePct = stats.CritDamage * 100f;
                float nextDamagePct = (stats.CritDamage + PlayerStatsService.CritDamageGainPerUpgrade) * 100f;
                statValue.text = $"{currentDamagePct:F0}% → {nextDamagePct:F0}%";
                cost = game.Upgrades.GetCritDamageUpgradeCost();
                break;

            default:
                return;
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
            case UpgradeType.AttackSpeed:
                if (game.Stats.Current.AttackSpeed >= PlayerStatsService.MaxAttackSpeed - 0.0001f)
                {
                    Refresh();
                    return;
                }
                success = game.Upgrades.TryUpgradeAttackSpeed();
                break;
            case UpgradeType.CritChance:
                if (game.Stats.Current.CritChance >= PlayerStatsService.MaxCritChance)
                {
                    Refresh();
                    return;
                }
                success = game.Upgrades.TryUpgradeCritChance();
                break;
            case UpgradeType.CritDamage:
                success = game.Upgrades.TryUpgradeCritDamage();
                break;
            default:
                success = false;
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
