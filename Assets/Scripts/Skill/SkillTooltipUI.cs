using System.Collections;
using UnityEngine;
using TMPro;

public class SkillTooltipUI : MonoBehaviour
{
    public static SkillTooltipUI Instance { get; private set; }

    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private float displayDuration = 1.5f;

    private Coroutine hideCoroutine;

    private void Awake()
    {
        Instance = this;
        Hide();
    }

    public void Show(string message)
    {
        if (panel == null || messageText == null) return;

        messageText.text = message;
        panel.SetActive(true);

        if (hideCoroutine != null)
            StopCoroutine(hideCoroutine);

        hideCoroutine = StartCoroutine(AutoHideRoutine());
    }

    private IEnumerator AutoHideRoutine()
    {
        yield return new WaitForSeconds(displayDuration);
        Hide();
    }

    public void Hide()
    {
        if (panel != null)
            panel.SetActive(false);
    }
}