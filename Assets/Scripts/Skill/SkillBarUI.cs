using UnityEngine;

public class SkillBarUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SkillManager skillManager;
    [SerializeField] private SkillSlotUI[] slotUIs;

    private void Start()
    {
        if (skillManager == null)
            skillManager = FindFirstObjectByType<SkillManager>();

        for (int i = 0; i < slotUIs.Length; i++)
        {
            if (slotUIs[i] != null)
                slotUIs[i].Init(skillManager, i);
        }
    }
}