using System;
using UnityEngine;

public class SkillManager : MonoBehaviour
{
    [Serializable]
    public class SkillSlot
    {
        public SkillData data;
        [HideInInspector] public float currentCooldown;
        public bool IsReady => data != null && currentCooldown <= 0f;
    }

    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform enemySpawnRoot;

    [Header("스킬 슬롯 설정")]
    [SerializeField] private SkillSlot[] slots = new SkillSlot[4];

    public SkillSlot[] Slots => slots;

    private void Awake()
    {
        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManager>();
    }

    private void Update()
    {
        if (gameManager == null || !gameManager.IsGameStarted) return;

        BattleManager battle = gameManager.Battle;
        if (battle == null) return;

        for (int i = 0; i < slots.Length; i++)
        {
            SkillSlot slot = slots[i];
            if (slot.data == null) continue;

            if (slot.currentCooldown > 0f)
            {
                slot.currentCooldown = Mathf.Max(0f, slot.currentCooldown - Time.deltaTime);
            }

            if (slot.IsReady && battle.IsCombatActive && battle.CurrentEnemy != null)
            {
                AutoUseSkill(i, battle);
            }
        }
    }

    private void AutoUseSkill(int slotIndex, BattleManager battle)
    {
        SkillSlot slot = slots[slotIndex];
        slot.currentCooldown = slot.data.cooldown;

        int baseAttack = gameManager.Stats.Current.Attack;
        int finalDamage = Mathf.Max(1, Mathf.RoundToInt(baseAttack * slot.data.damageMultiplier));

        battle.ApplySkillDamage(finalDamage);

        if (slot.data.vfxPrefab != null)
        {
            Vector3 spawnPos = (playerTransform != null) ? playerTransform.position : Vector3.zero;
            GameObject vfx = Instantiate(slot.data.vfxPrefab, spawnPos, Quaternion.identity);
            Destroy(vfx, 2f);
        }

        if (playerTransform != null && !string.IsNullOrEmpty(slot.data.animTriggerName))
        {
            Animator playerAnim = playerTransform.GetComponentInChildren<Animator>();
            if (playerAnim != null)
                playerAnim.SetTrigger(slot.data.animTriggerName);
        }
    }
}