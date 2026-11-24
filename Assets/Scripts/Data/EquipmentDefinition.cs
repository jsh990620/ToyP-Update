using UnityEngine;

public enum EquipmentSlot {
    Weapon = 0,
    Armor = 1,
    Shield = 2,
    Helmet = 3,
    Shoulders = 4,
    Cape = 5
}
public enum EquipmentRarity { Common, Rare, Epic }

// 장비 종류의 원본 설정 데이터. 런타임에 수정하지 않는다.
[CreateAssetMenu(fileName = "Equipment_", menuName = "Idle RPG/Equipment Definition")]
public class EquipmentDefinition : ScriptableObject
{
    public string id;
    public string displayName;
    public Sprite icon;
    public SPUMEquipmentVisual visual;
    public EquipmentSlot slot;
    public EquipmentRarity rarity;

    [Min(0)] public int minAttack;
    [Min(0)] public int maxAttack;
    [Min(0)] public int minHp;
    [Min(0)] public int maxHp;
}
