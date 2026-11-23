using System;

public struct PlayerStats
{
    public int Attack;
    public int MaxHp;
    public float AttackSpeed; // 배율: 1.0 = 기존 공격 주기

    public PlayerStats(int attack, int maxHp, float attackSpeed = 1f)
    {
        Attack = attack;
        MaxHp = maxHp;
        AttackSpeed = attackSpeed;
    }
}

// 모든 능력치의 계산 지점은 이 클래스 한 곳만 둔다.
public class PlayerStatsService
{
    public const int AttackGainPerUpgrade = 3;
    public const int HpGainPerUpgrade = 20;
    public const float AttackSpeedGainPerUpgrade = 0.05f;
    public const float BaseAttackSpeed = 1f;

    private readonly GameData data;
    public PlayerStats Current { get; private set; }
    public event Action Changed;

    public PlayerStatsService(GameData data, EquipmentManager equipment, UpgradeManager upgrade)
    {
        this.data = data;
        equipment.Changed += Recalculate;
        upgrade.Changed += Recalculate;
        Recalculate();
    }

    private void Recalculate()
    {
        int attack = 10 + (data.level - 1) * 2 + data.attackUpgradeLevel * AttackGainPerUpgrade;
        int maxHp = 100 + (data.level - 1) * 12 + data.hpUpgradeLevel * HpGainPerUpgrade;

        foreach (EquipmentInstance item in data.inventory)
        {
            if (!item.isEquipped) continue;
            attack += item.bonusAttack;
            maxHp += item.bonusHp;
        }

        float attackSpeed = BaseAttackSpeed
            + Math.Max(0, data.attackSpeedUpgradeLevel) * AttackSpeedGainPerUpgrade;

        Current = new PlayerStats(attack, maxHp, attackSpeed);
        Changed?.Invoke();
    }
}
