using UnityEngine;

public enum EquipmentSlot { Weapon, Armor }
public enum EquipmentRarity { Common, Rare, Epic }

// 장비 종류의 원본 설정 데이터. 런타임에 수정하지 않는다.
[CreateAssetMenu(fileName = "Equipment_", menuName = "Idle RPG/Equipment Definition")]
public class EquipmentDefinition : ScriptableObject
{
    public string visualId;
    public SPUMEquipmentVisual visualData;
    public string id;
    public string displayName;
    public Sprite icon;
    public EquipmentSlot slot;
    public EquipmentRarity rarity;

    [Min(0)] public int minAttack;
    [Min(0)] public int maxAttack;
    [Min(0)] public int minHp;
    [Min(0)] public int maxHp;
}
