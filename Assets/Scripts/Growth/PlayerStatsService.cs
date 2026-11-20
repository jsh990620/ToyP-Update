using System;

public struct PlayerStats
{
    public int Attack;
    public int MaxHp;

    public PlayerStats(int attack, int maxHp)
    {
        Attack = attack;
        MaxHp = maxHp;
    }
}

// 모든 능력치의 계산 지점은 이 클래스 한 곳만 둔다.
public class PlayerStatsService
{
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
        int attack = 10 + (data.level - 1) * 2 + data.attackUpgradeLevel * 3;
        int maxHp = 100 + (data.level - 1) * 12 + data.hpUpgradeLevel * 20;

        foreach (EquipmentInstance item in data.inventory)
        {
            if (!item.isEquipped) continue;
            attack += item.bonusAttack;
            maxHp += item.bonusHp;
        }

        Current = new PlayerStats(attack, maxHp);
        Changed?.Invoke();
    }
}
