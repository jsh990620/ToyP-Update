using System;

public class UpgradeManager
{
    private const float FloatEpsilon = 0.0001f;

    private readonly GameData data;
    private readonly CurrencyManager currency;
    public event Action Changed;

    public int Level => data.level;
    public long Exp => data.exp;
    public int AttackUpgradeLevel => data.attackUpgradeLevel;
    public int HpUpgradeLevel => data.hpUpgradeLevel;
    public int AttackSpeedUpgradeLevel => data.attackSpeedUpgradeLevel;
    public int CritChanceUpgradeLevel => data.critChanceUpgradeLevel;
    public int CritDamageUpgradeLevel => data.critDamageUpgradeLevel;

    public UpgradeManager(GameData data, CurrencyManager currency)
    {
        this.data = data;
        this.currency = currency;
    }

    // 50스테이지(시간당 약 470만 G) 기준 밸런싱된 비용 공식
    public long GetAttackUpgradeCost() => CalculateExpCost(10L, 1.11, data.attackUpgradeLevel);
    public long GetHpUpgradeCost() => CalculateExpCost(10L, 1.11, data.hpUpgradeLevel);
    public long GetAttackSpeedUpgradeCost() => CalculateExpCost(50L, 1.055, data.attackSpeedUpgradeLevel); // Lv.200 MAX
    public long GetCritChanceUpgradeCost() => CalculateExpCost(50L, 1.011, data.critChanceUpgradeLevel);   // Lv.950 MAX
    public long GetCritDamageUpgradeCost() => CalculateExpCost(30L, 1.13, data.critDamageUpgradeLevel);

    // 50스테이지 기준 캐릭터 레벨 약 45~55 도달 템포
    public long GetExpRequired() => CalculateExpCost(50L, 1.18, Math.Max(0, data.level - 1));

    private long CalculateExpCost(long baseCost, double growthRate, int level)
    {
        double raw = baseCost * Math.Pow(growthRate, Math.Max(0, level));
        
        if (double.IsInfinity(raw) || raw >= long.MaxValue / 2.0)
            return long.MaxValue / 2L;

        if (raw >= 100)
            return (long)(Math.Floor(raw / 10.0) * 10);

        return Math.Max(1L, (long)Math.Round(raw));
    }

    public bool TryUpgradeAttack()
    {
        if (!currency.TrySpendGold(GetAttackUpgradeCost())) return false;
        data.attackUpgradeLevel++;
        Changed?.Invoke();
        return true;
    }

    public bool TryUpgradeHp()
    {
        if (!currency.TrySpendGold(GetHpUpgradeCost())) return false;
        data.hpUpgradeLevel++;
        Changed?.Invoke();
        return true;
    }

    public bool TryUpgradeAttackSpeed()
    {
        float currentSpeed = PlayerStatsService.BaseAttackSpeed
            + Math.Max(0, data.attackSpeedUpgradeLevel) * PlayerStatsService.AttackSpeedGainPerUpgrade;

        if (currentSpeed >= PlayerStatsService.MaxAttackSpeed - FloatEpsilon) return false;
        if (!currency.TrySpendGold(GetAttackSpeedUpgradeCost())) return false;
        
        data.attackSpeedUpgradeLevel++;
        Changed?.Invoke();
        return true;
    }

    public bool TryUpgradeCritChance()
    {
        float currentChance = PlayerStatsService.BaseCritChance
            + Math.Max(0, data.critChanceUpgradeLevel) * PlayerStatsService.CritChanceGainPerUpgrade;

        if (currentChance >= PlayerStatsService.MaxCritChance - FloatEpsilon) return false;
        if (!currency.TrySpendGold(GetCritChanceUpgradeCost())) return false;
        
        data.critChanceUpgradeLevel++;
        Changed?.Invoke();
        return true;
    }

    public bool TryUpgradeCritDamage()
    {
        if (!currency.TrySpendGold(GetCritDamageUpgradeCost())) return false;
        data.critDamageUpgradeLevel++;
        Changed?.Invoke();
        return true;
    }

    public void GrantExp(long amount)
    {
        if (amount <= 0) return;
        data.exp = checked(data.exp + amount);
        while (data.exp >= GetExpRequired())
        {
            data.exp -= GetExpRequired();
            data.level++;
        }
        Changed?.Invoke();
    }
}
