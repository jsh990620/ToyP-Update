using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 게임이 시작된 뒤 성장 UI를 초기화합니다.
[DisallowMultipleComponent]
public class UILevelUpPanel : MonoBehaviour
{
    [Header("GameManager")]
    [SerializeField] private GameManager gameManager;

    [Header("Header")]
    [SerializeField] private TMP_Text goldText;

    [Header("LevelInfo")]
    [SerializeField] private TMP_Text levelValue;
    [SerializeField] private Slider expSlider;
    [SerializeField] private TMP_Text expText;

    [Header("UpgradeList의 세 행")]
    [SerializeField] private UIUpgradeRow attackRow;
    [SerializeField] private UIUpgradeRow healthRow;
    [SerializeField] private UIUpgradeRow speedRow;
    [SerializeField] private UIUpgradeRow critChanceRow;
    [SerializeField] private UIUpgradeRow critDamageRow;

    private bool initialized;

    private void OnEnable()
    {
        if (gameManager == null || goldText == null || levelValue == null ||
            expSlider == null || expText == null || attackRow == null ||
            healthRow == null || speedRow == null || critChanceRow == null ||
            critDamageRow == null)
        {
            Debug.LogError("UILevelUpPanel: GameManager 또는 UI 슬롯 연결이 누락되었습니다.", this);
            enabled = false;
            return;
        }

        TryInitialize();
    }

    private void Update()
    {
        if (!initialized) TryInitialize();
    }

    private void TryInitialize()
    {
        if (initialized || gameManager == null || !gameManager.IsGameStarted)
            return;

        if (gameManager.Currency == null || gameManager.Upgrades == null ||
            gameManager.Stats == null)
            return;

        attackRow.Initialize(gameManager);
        healthRow.Initialize(gameManager);
        speedRow.Initialize(gameManager);
        critChanceRow.Initialize(gameManager);
        critDamageRow.Initialize(gameManager);

        gameManager.Currency.Changed += Refresh;
        gameManager.Upgrades.Changed += Refresh;
        gameManager.Stats.Changed += Refresh; // 장비 착용 시 공격력/체력 수치도 즉시 갱신
        initialized = true;
        Refresh();
    }

    private void Refresh()
    {
        if (!initialized) return;

        goldText.text = $"{gameManager.Currency.Gold:N0} G";
        levelValue.text = $"Lv. {gameManager.Upgrades.Level}";

        long required = gameManager.Upgrades.GetExpRequired();
        long current = gameManager.Upgrades.Exp;
        expSlider.minValue = 0f;
        expSlider.maxValue = 1f;
        expSlider.SetValueWithoutNotify(required > 0 ? (float)current / required : 0f);
        expText.text = $"{current:N0}/{required:N0} EXP";

        attackRow.Refresh();
        healthRow.Refresh();
        speedRow.Refresh();
        critChanceRow.Refresh();
        critDamageRow.Refresh();
    }

    private void OnDisable()
    {
        if (!initialized || gameManager == null) return;
        gameManager.Currency.Changed -= Refresh;
        gameManager.Upgrades.Changed -= Refresh;
        gameManager.Stats.Changed -= Refresh;
        initialized = false;
    }
}
