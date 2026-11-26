using System;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentManager
{
    private readonly GameData data;
    private readonly CurrencyManager currency;
    private readonly EquipmentCatalog catalog;
    public event Action Changed;

    public const int InventoryCapacity = 100;
    public IReadOnlyList<EquipmentInstance> Inventory => data.inventory;

    public EquipmentManager(GameData data, CurrencyManager currency, EquipmentCatalog catalog)
    {
        this.data = data;
        this.currency = currency;
        this.catalog = catalog;
    }

    public EquipmentInstance GetEquipped(EquipmentSlot slot)
    {
        return data.inventory.Find(item =>
        {
            EquipmentDefinition definition = GetDefinition(item);
            return item.isEquipped && definition != null && definition.slot == slot;
        });
    }

    public EquipmentDefinition GetDefinition(EquipmentInstance item)
    {
        return item == null ? null : catalog.FindById(item.definitionId);
    }

    // 획득한 장비는 즉시 인벤토리에 저장한다. UI 선택 여부와 무관하게 보유된다.
    public bool TryDraw(out EquipmentInstance item)
    {
        item = null;
        if (data.inventory.Count >= InventoryCapacity) return false;

        EquipmentDefinition definition = catalog.Roll();
        if (definition == null || !currency.TrySpendLamps(1)) return false;

        item = new EquipmentInstance
        {
            instanceId = Guid.NewGuid().ToString("N"),
            definitionId = definition.id,
            bonusAttack = UnityEngine.Random.Range(Math.Min(definition.minAttack, definition.maxAttack),
                Math.Max(definition.minAttack, definition.maxAttack) + 1),
            bonusHp = UnityEngine.Random.Range(Math.Min(definition.minHp, definition.maxHp),
                Math.Max(definition.minHp, definition.maxHp) + 1),
            isEquipped = false
        };

        data.inventory.Add(item);
        Changed?.Invoke();
        return true;
    }

    public bool TryDraw(out EquipmentInstance item, bool autoEquipOnDraw)
    {
        if (!TryDraw(out item))
            return false;

        if (autoEquipOnDraw)
            TryEquip(item.instanceId);

        return true;
    }

    public bool TryEquip(string instanceId)
    {
        EquipmentInstance target = data.inventory.Find(x => x.instanceId == instanceId);
        if (target == null) return false;
        EquipmentDefinition targetDefinition = GetDefinition(target);
        if (targetDefinition == null) return false;

        foreach (EquipmentInstance item in data.inventory)
        {
            EquipmentDefinition definition = GetDefinition(item);
            if (definition != null && definition.slot == targetDefinition.slot)
                item.isEquipped = false;
        }

        target.isEquipped = true;
        Changed?.Invoke();
        return true;
    }

    public bool TryUnequip(string instanceId)
    {
        EquipmentInstance item = data.inventory.Find(x => x.instanceId == instanceId);

        if (item == null || !item.isEquipped)
            return false;

        item.isEquipped = false;
        Changed?.Invoke();
        return true;
    }

    public bool ToggleLock(string instanceId)
    {
        var item = data.inventory.Find(x => x.instanceId == instanceId);
        if (item == null) return false;
        item.isLocked = !item.isLocked;
        Changed?.Invoke();
        return true;
    }

    private long SalePrice(EquipmentInstance item)
    {
        if (item == null || item.isEquipped || item.isLocked) return 0;
        var definition = GetDefinition(item);
        if (definition == null) return 0;
        switch (definition.rarity)
        {
            case EquipmentRarity.Epic: return 100;
            case EquipmentRarity.Rare: return 40;
            default: return 10;
        }
    }

    public bool CanSell(EquipmentInstance item) => SalePrice(item) > 0;

    public bool TrySell(string instanceId)
    {
        var item = data.inventory.Find(x => x.instanceId == instanceId);
        long price = SalePrice(item);
        if (price == 0 || currency.Gold > long.MaxValue - price) return false;
        data.inventory.Remove(item);
        currency.AddGold(price);
        Changed?.Invoke();
        return true;
    }

    public bool TrySellAllUnlocked()
    {
        long total = 0;
        foreach (var item in data.inventory) total += SalePrice(item);
        if (total == 0 || currency.Gold > long.MaxValue - total) return false;

        data.inventory.RemoveAll(CanSell);
        currency.AddGold(total);
        Changed?.Invoke();
        return true;
    }
}
