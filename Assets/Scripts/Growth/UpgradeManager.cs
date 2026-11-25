using System;

public class UpgradeManager
{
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

    public long GetAttackUpgradeCost() => 30L + data.attackUpgradeLevel * 20L;
    public long GetHpUpgradeCost() => 30L + data.hpUpgradeLevel * 20L;
    // 새 능력치의 테스트용 비용 공식: 50G부터 30G씩 증가.
    public long GetAttackSpeedUpgradeCost() => 50L + data.attackSpeedUpgradeLevel * 30L;
    public long GetCritChanceUpgradeCost() => 50L + data.critChanceUpgradeLevel * 30L;
    public long GetCritDamageUpgradeCost() => 50L + data.critDamageUpgradeLevel * 30L;
    public long GetExpRequired() => 30L * data.level;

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
        if (!currency.TrySpendGold(GetAttackSpeedUpgradeCost())) return false;
        data.attackSpeedUpgradeLevel++;
        Changed?.Invoke();
        return true;
    }

    public bool TryUpgradeCritChance()
    {
        float currentChance = PlayerStatsService.BaseCritChance
            + Math.Max(0, data.critChanceUpgradeLevel) * PlayerStatsService.CritChanceGainPerUpgrade;

        if (currentChance >= PlayerStatsService.MaxCritChance) return false;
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
