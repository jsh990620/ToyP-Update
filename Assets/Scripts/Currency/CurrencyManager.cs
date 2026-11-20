using System;

public class CurrencyManager
{
    private readonly GameData data;
    public event Action Changed;

    public long Gold => data.gold;
    public int Lamps => data.lamps;

    public CurrencyManager(GameData data) { this.data = data; }

    public void AddGold(long amount)
    {
        if (amount <= 0) return;
        data.gold = checked(data.gold + amount);
        Changed?.Invoke();
    }

    public bool TrySpendGold(long amount)
    {
        if (amount <= 0 || data.gold < amount) return false;
        data.gold -= amount;
        Changed?.Invoke();
        return true;
    }

    public void AddLamps(int amount)
    {
        if (amount <= 0) return;
        data.lamps = checked(data.lamps + amount);
        Changed?.Invoke();
    }

    public bool TrySpendLamps(int amount)
    {
        if (amount <= 0 || data.lamps < amount) return false;
        data.lamps -= amount;
        Changed?.Invoke();
        return true;
    }
}
