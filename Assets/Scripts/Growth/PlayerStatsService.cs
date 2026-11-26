using System;

public struct PlayerStats
{
    public int Attack;
    public int MaxHp;
    public float AttackSpeed; // 배율: 1.0 = 기존 공격 주기
    public float CritChance;
    public float CritDamage;

    public PlayerStats(int attack, int maxHp, float attackSpeed = 1f, float critChance = 1f, float critDamge = 1f)
    {
        Attack = attack;
        MaxHp = maxHp;
        AttackSpeed = attackSpeed;
        CritChance = critChance;
        CritDamage = critDamge;
    }
}

// 모든 능력치의 계산 지점은 이 클래스 한 곳만 둔다.
public class PlayerStatsService
{
    // 1. 기본값 및 강화당 상승량 상수 추가
    public const int AttackGainPerUpgrade = 2;
    public const int HpGainPerUpgrade = 20;

    public const float BaseAttackSpeed = 1f;
    public const float AttackSpeedGainPerUpgrade = 0.02f;
    public const float MaxAttackSpeed = 5f;
    
    public const float BaseCritChance = 5f;             // 예: 기본 5%
    public const float CritChanceGainPerUpgrade = 0.1f;   // 예: 강화당 +1%
    public const float MaxCritChance = 100f;            // 치명타확률 상한선
    
    public const float BaseCritDamage = 1.5f;           // 예: 기본 1.5배 (150%)
    public const float CritDamageGainPerUpgrade = 0.05f; // 예: 강화당 +0.1배 (+10%)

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
        int maxHp = 100 + (data.level - 1) * 18 + data.hpUpgradeLevel * HpGainPerUpgrade;

        foreach (EquipmentInstance item in data.inventory)
        {
            if (!item.isEquipped) continue;
            attack += item.bonusAttack;
            maxHp += item.bonusHp;
        }

        float attackSpeed = BaseAttackSpeed
            + Math.Max(0, data.attackSpeedUpgradeLevel) * AttackSpeedGainPerUpgrade;

        float critChance = BaseCritChance
            + Math.Max(0, data.critChanceUpgradeLevel) * CritChanceGainPerUpgrade;

        float critDamage = BaseCritDamage
            + Math.Max(0, data.critDamageUpgradeLevel) * CritDamageGainPerUpgrade;
        
        
        attackSpeed = Math.Clamp(attackSpeed, 0f, MaxAttackSpeed);
        critChance = Math.Clamp(critChance, 0, MaxCritChance);

        Current = new PlayerStats(attack, maxHp, attackSpeed, critChance, critDamage);
        Changed?.Invoke();
    }
}
