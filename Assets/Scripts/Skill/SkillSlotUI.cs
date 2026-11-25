using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SkillSlotUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image iconImage;          // 스킬 아이콘 표시용
    [SerializeField] private Image cooldownOverlay;     // 쿨타임용 Filled 이미지
    [SerializeField] private TMP_Text cooldownText;     // 남은 시간 텍스트

    private SkillManager skillManager;
    private int slotIndex;

    public void Init(SkillManager manager, int index)
    {
        skillManager = manager;
        slotIndex = index;

        RefreshIcon();
    }

    public void RefreshIcon()
    {
        if (skillManager == null || slotIndex >= skillManager.Slots.Length) return;

        SkillData data = skillManager.Slots[slotIndex].data;
        if (data != null && data.icon != null)
        {
            iconImage.sprite = data.icon;
            iconImage.color = Color.white;
        }
        else
        {
            // 장착된 스킬이 없을 때 어두운 빈칸 표시
            iconImage.sprite = null;
            iconImage.color = new Color(0.15f, 0.15f, 0.15f, 0.8f);
        }
    }

    private void Update()
    {
        if (skillManager == null || slotIndex >= skillManager.Slots.Length) return;

        var slot = skillManager.Slots[slotIndex];
        if (slot.data == null)
        {
            if (cooldownOverlay != null) cooldownOverlay.fillAmount = 0f;
            if (cooldownText != null) cooldownText.text = "";
            return;
        }

        // 쿨타임 시각화
        if (slot.currentCooldown > 0f && slot.data.cooldown > 0f)
        {
            float ratio = slot.currentCooldown / slot.data.cooldown;
            if (cooldownOverlay != null) cooldownOverlay.fillAmount = ratio;
            
            // 1초 미만일 때는 "0.5s", 1초 이상일 때는 "3s" 형태로 직관적인 표시
            if (cooldownText != null) 
                cooldownText.text = slot.currentCooldown < 1f 
                    ? slot.currentCooldown.ToString("F1") 
                    : Mathf.CeilToInt(slot.currentCooldown).ToString();
        }
        else
        {
            if (cooldownOverlay != null) cooldownOverlay.fillAmount = 0f;
            if (cooldownText != null) cooldownText.text = ""; // 쿨타임 완료 시 숫자 가림
        }
    }
}