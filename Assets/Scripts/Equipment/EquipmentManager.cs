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
        return TryDraw(out item, false);
    }

    public bool TryDraw(out EquipmentInstance item, bool equipImmediately)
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
        if (equipImmediately) EquipInSlot(item, definition.slot);
        Changed?.Invoke();
        return true;
    }

    public bool TryEquip(string instanceId)
    {
        EquipmentInstance target = data.inventory.Find(x => x.instanceId == instanceId);
        if (target == null) return false;
        EquipmentDefinition targetDefinition = GetDefinition(target);
        if (targetDefinition == null) return false;

        EquipInSlot(target, targetDefinition.slot);
        Changed?.Invoke();
        return true;
    }

    private void EquipInSlot(EquipmentInstance target, EquipmentSlot slot)
    {
        foreach (EquipmentInstance item in data.inventory)
        {
            EquipmentDefinition definition = GetDefinition(item);
            if (definition != null && definition.slot == slot)
                item.isEquipped = false;
        }

        target.isEquipped = true;
    }

    public bool TrySell(string instanceId)
    {
        EquipmentInstance item = data.inventory.Find(x => x.instanceId == instanceId);
        if (item == null || item.isEquipped) return false;

        EquipmentDefinition definition = GetDefinition(item);
        if (definition == null) return false;

        long price = definition.rarity == EquipmentRarity.Epic ? 100L
            : definition.rarity == EquipmentRarity.Rare ? 40L : 10L;

        data.inventory.Remove(item);
        currency.AddGold(price);
        Changed?.Invoke();
        return true;
    }
}
