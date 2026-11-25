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

            if (slots[i].currentCooldown <= 0f && canAttack)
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
            if (battleManager != null)
            {
                int dmg = Mathf.RoundToInt(battleManager.CurrentAttack * skill.damageMultiplier);
                battleManager.ApplySkillDamage(dmg);
            }
        }
        else if (skill.skillType == SkillType.Heal)
        {
            if (battleManager != null)
            {
                battleManager.HealPlayer(skill.healRatio);
            }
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

        if (!string.IsNullOrEmpty(skill.animTriggerName) && playerAnimator != null)
        {
            playerAnimator.SetTrigger(skill.animTriggerName);
        }
    }

    // 끄기 직전 남은 쿨타임 저장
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

    // 게임 시작(Continue) 시 저장된 쿨타임 불러오기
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

    // 새 게임(New Start) 버튼을 누를 때 쿨타임 기록 초기화용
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

    // 에디터 Play 종료, PC 창 닫기, 모바일 백그라운드 전환 시 모두 자동 저장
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