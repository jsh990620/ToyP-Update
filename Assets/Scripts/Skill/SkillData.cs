using UnityEngine;

public enum SkillType
{
    SingleAttack,
    Heal
}

[CreateAssetMenu(fileName = "NewSkillData", menuName = "GameData/SkillData")]
public class SkillData : ScriptableObject
{
    [Header("기본 정보")]
    public string skillId;
    public string skillName;
    public Sprite icon;

    [Header("해금 조건")]
    [Min(1)] public int unlockLevel = 10;

    [Header("수치 설정")]
    public SkillType skillType;
    public float cooldown = 10f;
    public float damageMultiplier = 1.7f;
    [Min(1)] public int hitCount = 1;
    public float hitInterval = 0.12f;
    public float hitDelay = 0f;
    [Range(0f, 1f)] public float healRatio = 0.3f;
    public float duration = 0f;

    [Header("연출")]
    public GameObject vfxPrefab;
    public Vector3 vfxOffset;
    public string animTriggerName;
    public float vfxDelay = 0f;
    public float castLockDuration = 0.5f; // 이 스킬 시전 중 다른 스킬 및 기본 공격을 막는 시간(초)
}