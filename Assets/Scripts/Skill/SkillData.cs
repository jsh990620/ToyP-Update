using UnityEngine;

public enum SkillType
{
    SingleAttack,   // 단일 대상 공격
    AreaAttack,     // 광역 공격
    Buff            // 버프
}

[CreateAssetMenu(fileName = "NewSkill", menuName = "IdleRPG/Skill Data")]
public class SkillData : ScriptableObject
{
    [Header("기본 정보")]
    public string skillId;
    public string skillName;
    public Sprite icon;

    [Header("수치 설정")]
    public SkillType skillType = SkillType.SingleAttack;
    public float cooldown = 5f;           // 재사용 대기시간 (초)
    public float damageMultiplier = 2.5f; // 기본 공격력 배율 (예: 2.5 = 250%)
    public float duration = 0f;           // 버프 지속시간

    [Header("연출")]
    public GameObject vfxPrefab;          // 검기 이펙트 프리팹
    public string animTriggerName = "Attack"; // SPUM 공격 애니메이션 트리거명
}