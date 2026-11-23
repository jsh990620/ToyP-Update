using UnityEngine;
using UnityEngine.UI;

// Canvas에 붙여 Slider 두 개를 연결합니다. 별도 HP 데이터를 보유하지 않습니다.
public class BattleHealthBars : MonoBehaviour
{
    [SerializeField] private GameManager game;
    [SerializeField] private Slider playerHpSlider;
    [SerializeField] private Slider enemyHpSlider;

    private void Start()
    {
        if (game == null || game.Battle == null)
        {
            Debug.LogError("BattleHealthBars: GameManager를 연결하세요.", this);
            enabled = false;
            return;
        }

        game.Battle.Changed += Refresh;
        Refresh();
    }

    private void Refresh()
    {
        if (playerHpSlider != null)
        {
            playerHpSlider.minValue = 0;
            playerHpSlider.maxValue = Mathf.Max(1, game.Stats.Current.MaxHp);
            playerHpSlider.value = Mathf.Clamp(game.Battle.PlayerHp, 0, playerHpSlider.maxValue);
        }

        if (enemyHpSlider != null)
        {
            EnemySnapshot enemy = game.Battle.CurrentEnemy;
            enemyHpSlider.minValue = 0;
            enemyHpSlider.maxValue = enemy != null ? Mathf.Max(1, enemy.MaxHp) : 1;
            enemyHpSlider.value = enemy != null ? Mathf.Clamp(game.Battle.EnemyHp, 0, enemyHpSlider.maxValue) : 0;
        }
    }

    private void OnDestroy()
    {
        if (game != null && game.Battle != null)
            game.Battle.Changed -= Refresh;
    }
}
