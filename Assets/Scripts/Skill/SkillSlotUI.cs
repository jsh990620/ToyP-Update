using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class SkillSlotUI : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    [Header("기존 UI 요소")]
    [SerializeField] private Image iconImage;
    [SerializeField] private Image cooldownFillImage;
    [SerializeField] private TextMeshProUGUI cooldownText;

    [Header("잠금 UI 요소")]
    [SerializeField] private GameObject lockIconObject;

    private SkillManager skillManager;
    private int slotIndex;
    private bool isLocked;

    private void Awake()
    {
        if (skillManager == null)
            skillManager = FindFirstObjectByType<SkillManager>();
    }

    public void Init(SkillManager manager, int index)
    {
        skillManager = manager;
        slotIndex = index;

        if (skillManager != null && slotIndex < skillManager.slots.Length)
        {
            var data = skillManager.slots[slotIndex].data;
            if (data != null && iconImage != null)
            {
                iconImage.sprite = data.icon;
            }
        }
    }

    private void Update()
    {
        if (skillManager == null || slotIndex >= skillManager.slots.Length) return;

        var slot = skillManager.slots[slotIndex];
        if (slot.data == null) return;

        isLocked = !skillManager.IsUnlocked(slotIndex);

        if (lockIconObject != null && lockIconObject.activeSelf != isLocked)
        {
            lockIconObject.SetActive(isLocked);
        }

        if (isLocked)
        {
            if (iconImage != null) iconImage.color = new Color(0.4f, 0.4f, 0.4f, 1f);
            if (cooldownFillImage != null) cooldownFillImage.fillAmount = 0f;
            if (cooldownText != null) cooldownText.text = "";
            return;
        }

        if (iconImage != null) iconImage.color = Color.white;

        if (slot.currentCooldown > 0f)
        {
            if (cooldownFillImage != null)
                cooldownFillImage.fillAmount = slot.currentCooldown / slot.data.cooldown;
            if (cooldownText != null)
                cooldownText.text = Mathf.CeilToInt(slot.currentCooldown).ToString();
        }
        else
        {
            if (cooldownFillImage != null)
                cooldownFillImage.fillAmount = 0f;
            if (cooldownText != null)
                cooldownText.text = "";
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        ShowUnlockMessage();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        ShowUnlockMessage();
    }

    private void ShowUnlockMessage()
    {
        if (!isLocked || skillManager == null) return;

        var data = skillManager.slots[slotIndex].data;
        if (data != null && SkillTooltipUI.Instance != null)
        {
            SkillTooltipUI.Instance.Show($"Lv.{data.unlockLevel}에 해금됩니다");
        }
    }
}