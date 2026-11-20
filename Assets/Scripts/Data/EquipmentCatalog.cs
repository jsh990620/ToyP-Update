using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EquipmentCatalog", menuName = "Idle RPG/Equipment Catalog")]
public class EquipmentCatalog : ScriptableObject
{
    [SerializeField] private List<EquipmentDefinition> definitions = new List<EquipmentDefinition>();

    public EquipmentDefinition FindById(string id)
    {
        return definitions.Find(d => d != null && d.id == id);
    }

    // MVP 확률: 일반 75%, 희귀 20%, 영웅 5%.
    // 각 등급에 장비가 적어도 하나씩 설정되어 있어야 한다.
    public EquipmentDefinition Roll()
    {
        int roll = Random.Range(0, 100);
        EquipmentRarity rarity = roll < 75 ? EquipmentRarity.Common
            : roll < 95 ? EquipmentRarity.Rare : EquipmentRarity.Epic;

        var candidates = definitions.FindAll(d => d != null && d.rarity == rarity);
        if (candidates.Count == 0)
        {
            Debug.LogError($"EquipmentCatalog: {rarity} 등급 장비가 없습니다.");
            return null;
        }
        return candidates[Random.Range(0, candidates.Count)];
    }
}
