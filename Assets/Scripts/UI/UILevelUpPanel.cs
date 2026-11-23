using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 게임 데이터를 새 UI에 표시합니다. 기존 GameManager는 수정하지 않습니다.
[DisallowMultipleComponent]
public class UILevelUpPanel : MonoBehaviour
{
    [Header("씬의 GameRoot")]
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

    private bool initialized;

    private void Start()
    {
        if (gameManager == null || gameManager.Currency == null || gameManager.Upgrades == null ||
            gameManager.Stats == null || goldText == null || levelValue == null ||
            expSlider == null || expText == null || attackRow == null || healthRow == null || speedRow == null)
        {
            Debug.LogError("UILevelUpPanel: GameManager 또는 UI 슬롯 연결이 누락되었습니다.", this);
            enabled = false;
            return;
        }

        attackRow.Initialize(gameManager);
        healthRow.Initialize(gameManager);
        speedRow.Initialize(gameManager);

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
    }

    private void OnDestroy()
    {
        if (!initialized || gameManager == null) return;
        gameManager.Currency.Changed -= Refresh;
        gameManager.Upgrades.Changed -= Refresh;
        gameManager.Stats.Changed -= Refresh;
    }
}
