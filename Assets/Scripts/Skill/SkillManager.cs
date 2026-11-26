using System.Collections;
using UnityEngine;

public class SkillManager : MonoBehaviour
{
    [System.Serializable]
    public class SkillSlot
    {
        public SkillData data;
        public float currentCooldown;
    }

    [Header("필수 연결 참조")]
    [SerializeField] private BattleManager battleManager;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Animator playerAnimator;

    [Header("스킬 슬롯")]
    public SkillSlot[] slots;

    [Header("오토 설정")]
    public bool isAutoMode = true;
    public event System.Action<bool> AutoModeChanged;

    public bool IsCastingSkill => skillLockTimer > 0f;

    private const string CooldownSavePrefix = "SkillCooldown_";
    private const string AutoModeSaveKey = "SkillAutoMode";
    private float skillLockTimer = 0f;

    private void Awake()
    {
        if (battleManager == null)
            battleManager = FindFirstObjectByType<BattleManager>();
    }

    private void Start()
    {
        isAutoMode = PlayerPrefs.GetInt(AutoModeSaveKey, 1) == 1;
        LoadCooldowns();
        Debug.Log($"[SkillManager] 시작 시 오토 모드 상태: {(isAutoMode ? "AUTO ON" : "AUTO OFF")}");
        AutoModeChanged?.Invoke(isAutoMode);
    }

    public int GetPlayerLevel()
    {
        if (battleManager != null && battleManager.Upgrades != null)
        {
            return battleManager.Upgrades.Level;
        }
        return 1;
    }

    public bool IsUnlocked(int index)
    {
        if (index < 0 || index >= slots.Length || slots[index].data == null)
            return false;

        return GetPlayerLevel() >= slots[index].data.unlockLevel;
    }

    private void Update()
    {
        bool canAttack = (battleManager == null || battleManager.IsCombatActive);

        if (skillLockTimer > 0f)
        {
            skillLockTimer -= Time.deltaTime;
        }

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].data == null) continue;
            if (!IsUnlocked(i)) continue;

            if (slots[i].currentCooldown > 0f)
            {
                slots[i].currentCooldown -= Time.deltaTime;
                if (slots[i].currentCooldown < 0f)
                    slots[i].currentCooldown = 0f;
            }

            if (isAutoMode && slots[i].currentCooldown <= 0f && canAttack && skillLockTimer <= 0f)
            {
                UseSkill(i);
            }
        }
    }

    // 오토/수동 토글 버튼에 연결할 함수
    public void ToggleAutoMode()
    {
        isAutoMode = !isAutoMode;
        PlayerPrefs.SetInt(AutoModeSaveKey, isAutoMode ? 1 : 0);
        PlayerPrefs.Save();
        Debug.Log($"[SkillManager] 오토 모드 전환됨 -> {(isAutoMode ? "AUTO ON (자동)" : "AUTO OFF (수동)")}");
        AutoModeChanged?.Invoke(isAutoMode);
    }

    // 개별 스킬 아이콘 버튼(OnClick)에 연결할 함수 (index: 0, 1, 2)
    public void TryUseSkillManual(int index)
    {
        Debug.Log($"[SkillManager] 수동 스킬 버튼 클릭됨 (슬롯 index: {index})");

        if (isAutoMode)
        {
            Debug.LogWarning("[SkillManager] 수동 발동 무시됨: 현재 AUTO 모드가 켜져 있습니다.");
            return;
        }

        if (index < 0 || index >= slots.Length || slots[index].data == null)
        {
            Debug.LogWarning($"[SkillManager] 잘못된 슬롯 인덱스 또는 SkillData 누락 (index: {index})");
            return;
        }

        if (!IsUnlocked(index))
        {
            Debug.LogWarning($"[SkillManager] 잠긴 스킬입니다. (현재 Lv.{GetPlayerLevel()} / 필요 Lv.{slots[index].data.unlockLevel})");
            return;
        }

        bool canAttack = (battleManager == null || battleManager.IsCombatActive);
        if (!canAttack)
        {
            Debug.LogWarning("[SkillManager] 전투 중이 아니어서 스킬을 사용할 수 없습니다.");
            return;
        }

        if (slots[index].currentCooldown > 0f)
        {
            Debug.LogWarning($"[SkillManager] 쿨타임 중입니다. (남은 시간: {slots[index].currentCooldown:F1}초)");
            return;
        }

        if (skillLockTimer > 0f)
        {
            Debug.LogWarning($"[SkillManager] 다른 스킬 시전 모션 중입니다. (대기: {skillLockTimer:F2}초)");
            return;
        }

        Debug.Log($"[SkillManager] 수동 스킬 발동 성공! -> {slots[index].data.name}");
        UseSkill(index);
    }

    private void UseSkill(int index)
    {
        SkillData skill = slots[index].data;
        slots[index].currentCooldown = skill.cooldown;
        Debug.Log($"[SkillManager] 스킬 시전: {skill.name} (모드: {(isAutoMode ? "자동" : "수동")}, 쿨타임: {skill.cooldown}초)");

        if (skill.skillType == SkillType.SingleAttack)
        {
            float multiHitTime = skill.hitDelay + Mathf.Max(0, skill.hitCount - 1) * skill.hitInterval;
            skillLockTimer = Mathf.Max(skill.castLockDuration, multiHitTime);

            StartCoroutine(MultiHitRoutine(skill));
        }
        else if (skill.skillType == SkillType.Heal)
        {
            skillLockTimer = Mathf.Max(0f, skill.castLockDuration);

            if (battleManager != null)
            {
                battleManager.HealPlayer(skill.healRatio);
            }
        }

        if (skill.vfxPrefab != null && playerTransform != null)
        {
            StartCoroutine(SpawnVfxRoutine(skill));
        }

        if (!string.IsNullOrEmpty(skill.animTriggerName) && playerAnimator != null)
        {
            playerAnimator.SetTrigger(skill.animTriggerName);
        }
    }

    private IEnumerator SpawnVfxRoutine(SkillData skill)
    {
        if (skill.vfxDelay > 0f)
        {
            yield return new WaitForSeconds(skill.vfxDelay);
        }

        if (skill.vfxPrefab != null && playerTransform != null)
        {
            Vector3 spawnPos = playerTransform.position + skill.vfxOffset;
            GameObject vfx = Instantiate(skill.vfxPrefab, spawnPos, Quaternion.identity);

            if (skill.duration > 0f)
            {
                Destroy(vfx, skill.duration);
            }
        }
    }

    private IEnumerator MultiHitRoutine(SkillData skill)
    {
        if (skill.hitDelay > 0f)
        {
            yield return new WaitForSeconds(skill.hitDelay);
        }

        int count = Mathf.Max(1, skill.hitCount);
        bool playBasicAttackMotion = (count == 1 && string.IsNullOrEmpty(skill.animTriggerName));

        for (int i = 0; i < count; i++)
        {
            if (battleManager != null && battleManager.IsCombatActive)
            {
                int dmg = Mathf.RoundToInt(battleManager.CurrentAttack * skill.damageMultiplier);
                battleManager.ApplySkillDamage(dmg, playBasicAttackMotion);
            }

            if (i < count - 1 && skill.hitInterval > 0f)
            {
                yield return new WaitForSeconds(skill.hitInterval);
            }
        }
    }

    public void SaveCooldowns()
    {
        if (slots == null) return;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].data == null) continue;

            string key = GetSaveKey(slots[i].data, i);
            PlayerPrefs.SetFloat(key, Mathf.Max(0f, slots[i].currentCooldown));
        }
        PlayerPrefs.Save();
    }

    public void LoadCooldowns()
    {
        if (slots == null) return;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].data == null) continue;

            string key = GetSaveKey(slots[i].data, i);
            if (PlayerPrefs.HasKey(key))
            {
                float saved = PlayerPrefs.GetFloat(key, 0f);
                slots[i].currentCooldown = Mathf.Clamp(saved, 0f, slots[i].data.cooldown);
            }
        }
    }

    public void ResetSavedCooldowns()
    {
        if (slots == null) return;

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].data == null) continue;

            PlayerPrefs.DeleteKey(GetSaveKey(slots[i].data, i));
            slots[i].currentCooldown = 0f;
        }
        PlayerPrefs.Save();
    }

    private string GetSaveKey(SkillData data, int index)
    {
        string id = string.IsNullOrEmpty(data.skillId) ? $"slot_{index}" : data.skillId;
        return CooldownSavePrefix + id;
    }

    private void OnApplicationQuit()
    {
        SaveCooldowns();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
            SaveCooldowns();
    }
}