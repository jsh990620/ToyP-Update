using UnityEngine;

// 몬스터의 변하지 않는 원본 설정. 몬스터 종류마다 에셋을 하나씩 만든다.
[CreateAssetMenu(fileName = "Monster_", menuName = "Idle RPG/Monster Definition")]
public class MonsterDefinition : ScriptableObject
{
    [Header("Identity / View")]
    public string id;
    public string displayName;
    public GameObject prefab; // 추후 EnemyView가 생성할 외형. 지금 MVP에서는 없어도 전투 가능.

    [Header("Base Combat Stats (Stage 1 기준)")]
    [Min(1)] public int maxHp = 50;
    [Min(0)] public int attack = 5;
    [Min(0)] public int defense = 0;

    [Header("Rewards")]
    [Min(0)] public long goldReward = 5;
    [Min(0)] public int expReward = 5;
    [Range(0f, 1f)] public float lampDropChance = 0.25f;
    [Min(0)] public int lampReward = 1;
}
