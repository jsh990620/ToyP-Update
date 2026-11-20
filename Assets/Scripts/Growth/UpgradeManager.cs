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

    public UpgradeManager(GameData data, CurrencyManager currency)
    {
        this.data = data;
        this.currency = currency;
    }

    public long GetAttackUpgradeCost() => 30L + data.attackUpgradeLevel * 20L;
    public long GetHpUpgradeCost() => 30L + data.hpUpgradeLevel * 20L;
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
