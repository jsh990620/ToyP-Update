using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 전투 HP 표시 전용. BattleManager가 이미 계산한 값을 읽기만 한다.
// 기존 BattleHealthBars.cs를 이 파일로 교체해 사용한다.
public class BattleHealthBars : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager game;

    [Header("Sliders")]
    [SerializeField] private Slider playerHpSlider;
    [SerializeField] private Slider enemyHpSlider;

    [Header("Optional TextMeshPro UI")]
    [SerializeField] private TextMeshProUGUI playerHpText;
    [SerializeField] private TextMeshProUGUI enemyHpText;
    [SerializeField] private TextMeshProUGUI enemyNameText;

    private BattleManager battle;

    private void OnEnable()
    {
        if (game == null)
        {
            Debug.LogError("BattleHealthBars: GameManager 연결을 확인하세요.", this);
            enabled = false;
            return;
        }

        TryInitialize();
    }

    private void Update()
    {
        if (battle == null) TryInitialize();
    }

    private void TryInitialize()
    {
        if (battle != null || game == null || !game.IsGameStarted ||
            game.Battle == null || game.Stats == null)
            return;

        battle = game.Battle;
        battle.Changed += Refresh;
        Refresh();
    }

    private void Refresh()
    {
        if (battle == null || game == null || !game.IsGameStarted || game.Stats == null) return;

        int playerMaxHp = Mathf.Max(1, game.Stats.Current.MaxHp);
        int playerHp = Mathf.Clamp(battle.PlayerHp, 0, playerMaxHp);

        if (playerHpSlider != null)
        {
            playerHpSlider.minValue = 0;
            playerHpSlider.maxValue = playerMaxHp;
            playerHpSlider.SetValueWithoutNotify(playerHp);
        }

        if (playerHpText != null)
            playerHpText.text = $"{playerHp:N0} / {playerMaxHp:N0}";

        EnemySnapshot enemy = battle.CurrentEnemy;
        int enemyMaxHp = enemy != null ? Mathf.Max(1, enemy.MaxHp) : 1;
        int enemyHp = enemy != null ? Mathf.Clamp(battle.EnemyHp, 0, enemyMaxHp) : 0;

        if (enemyHpSlider != null)
        {
            enemyHpSlider.minValue = 0;
            enemyHpSlider.maxValue = enemyMaxHp;
            enemyHpSlider.SetValueWithoutNotify(enemyHp);
        }

        if (enemyHpText != null)
            enemyHpText.text = enemy != null ? $"{enemyHp:N0} / {enemyMaxHp:N0}" : "-- / --";

        if (enemyNameText != null)
            enemyNameText.text = enemy != null ? enemy.Name + (enemy.IsBoss ? " [BOSS]" : "") : "몬스터 없음";
    }

    private void OnDisable()
    {
        if (battle != null)
            battle.Changed -= Refresh;

        battle = null;
    }
}
