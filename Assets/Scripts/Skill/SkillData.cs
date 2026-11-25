using UnityEngine;

public enum SkillType
{
    SingleAttack,
    Heal // 회복 스킬 추가
}

[CreateAssetMenu(fileName = "NewSkillData", menuName = "GameData/SkillData")]
public class SkillData : ScriptableObject
{
    [Header("기본 정보")]
    public string skillId;
    public string skillName;
    public Sprite icon;

    [Header("해금 조건")]
    [Min(1)] public int unlockLevel = 10; // 검기: 10, 회복: 5 설정

    [Header("수치 설정")]
    public SkillType skillType;
    public float cooldown = 10f;
    public float damageMultiplier = 1.7f; // 공격 스킬 배율
    [Range(0f, 1f)] public float healRatio = 0.3f; // 회복 스킬 비율 (예: 최대 체력의 30%)
    public float duration = 0f;

    [Header("연출")]
    public GameObject vfxPrefab;
    public Vector3 vfxOffset; // 플레이어 기준 이펙트 생성 위치 보정
    public string animTriggerName;
}