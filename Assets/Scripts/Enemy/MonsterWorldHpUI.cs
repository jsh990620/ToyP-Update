using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 각 몬스터 프리팹의 World Space Canvas에 붙인다.
// 몬스터 루트의 자식이므로 몬스터가 이동하면 UI도 함께 이동한다.
[DisallowMultipleComponent]
public class MonsterWorldHpUI : MonoBehaviour
{
    [Header("Prefab children")]
    [SerializeField] private Slider hpSlider;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text hpText;

    private BattleManager battle;
    private EnemySnapshot snapshot;

    public void Initialize(BattleManager source, EnemySnapshot spawnedEnemy)
    {
        if (battle != null) battle.Changed -= Refresh;

        battle = source;
        snapshot = spawnedEnemy;
        if (battle == null || snapshot == null) return;

        battle.Changed += Refresh;
        Refresh();
    }

    private void Refresh()
    {
        if (battle == null || snapshot == null || !ReferenceEquals(battle.CurrentEnemy, snapshot)) return;

        int maxHp = Mathf.Max(1, snapshot.MaxHp);
        int hp = Mathf.Clamp(battle.EnemyHp, 0, maxHp);

        if (hpSlider != null)
        {
            hpSlider.minValue = 0;
            hpSlider.maxValue = maxHp;
            hpSlider.SetValueWithoutNotify(hp);
        }
        if (hpText != null) hpText.text = $"{hp:N0} / {maxHp:N0}";
        if (nameText != null)
            nameText.text = snapshot.IsBoss ? $"[BOSS] {snapshot.Name}" : snapshot.Name;
    }

    private void OnDestroy()
    {
        if (battle != null) battle.Changed -= Refresh;
    }
}
