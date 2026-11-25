using UnityEngine;
using TMPro; // 일반 Text를 쓰신다면 UnityEngine.UI로 변경

public class SkillTooltipUI : MonoBehaviour
{
    public static SkillTooltipUI Instance { get; private set; }

    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private Vector3 offset = new Vector3(0f, 65f, 0f);

    private void Awake()
    {
        Instance = this;
        Hide();
    }

    public void Show(string message, Vector3 slotWorldPos)
    {
        if (panel == null) return;

        messageText.text = message;
        panel.transform.position = slotWorldPos + offset;
        panel.SetActive(true);
    }

    public void Hide()
    {
        if (panel != null)
            panel.SetActive(false);
    }
}