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

    private const string CooldownSavePrefix = "SkillCooldown_";
    private float skillLockTimer = 0f; // 스킬 시전 중 다른 스킬 및 기본 공격 대기용 타이머

    public bool IsCastingSkill => skillLockTimer > 0f;

    private void Awake()
    {
        if (battleManager == null)
            battleManager = FindFirstObjectByType<BattleManager>();
    }

    private void Start()
    {
        LoadCooldowns();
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

        // 시전 잠금 타이머 감소
        if (skillLockTimer > 0f)
        {
            skillLockTimer -= Time.deltaTime;
        }

        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].data == null) continue;
            if (!IsUnlocked(i)) continue;

            // 쿨타임은 잠금 중에도 정상적으로 계속 감소
            if (slots[i].currentCooldown > 0f)
            {
                slots[i].currentCooldown -= Time.deltaTime;
                if (slots[i].currentCooldown < 0f)
                    slots[i].currentCooldown = 0f;
            }

            // 쿨타임 완료 + 전투 중 + 다른 스킬 시전 중이 아닐 때만 발동
            if (slots[i].currentCooldown <= 0f && canAttack && skillLockTimer <= 0f)
            {
                AutoUseSkill(i);
            }
        }
    }

private void AutoUseSkill(int index)
    {
        SkillData skill = slots[index].data;
        slots[index].currentCooldown = skill.cooldown;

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