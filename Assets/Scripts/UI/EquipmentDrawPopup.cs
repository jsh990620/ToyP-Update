using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentDrawPopup : MonoBehaviour
{
    [Header("상자와 장비")]
    [SerializeField] private Image chestImage;
    [SerializeField] private Sprite closedChest;
    [SerializeField] private Sprite openChest;
    [SerializeField] private Image glow;
    [SerializeField] private Image itemIcon;

    [Header("결과 카드")]
    [SerializeField] private GameObject resultCard;
    [SerializeField] private TMP_Text gradeText;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text statsText;

    [Header("뽑기 효과음")]
    [SerializeField] private AudioSource revealAudio;
    [SerializeField] private AudioClip chestDrawSound;
    [SerializeField] private AudioClip commonSound;
    [SerializeField] private AudioClip rareSound;
    [SerializeField] private AudioClip epicSound;

    [Header("연출 중 클릭을 받는 투명 버튼")]
    [SerializeField] private GameObject skipClickArea;

    private bool skipRequested;
    private bool openingSoundPlaying;
    private const float OpenTime = 1.5f;
    private Action equipAction;

    public void Show(Sprite icon, string gradeAndSlot, string itemName,
        string stats, Color gradeColor, EquipmentRarity rarity, Action onEquip)
    {
        gameObject.SetActive(true);
        StopAllCoroutines();
        skipRequested = false;
        openingSoundPlaying = false;
        if (skipClickArea) skipClickArea.SetActive(true);
        equipAction = onEquip;
        chestImage.sprite = closedChest;
        chestImage.rectTransform.localRotation = Quaternion.identity;
        itemIcon.sprite = icon;
        itemIcon.gameObject.SetActive(false);
        if (glow) glow.gameObject.SetActive(false);
        resultCard.SetActive(false);
        gradeText.text = gradeAndSlot;
        gradeText.color = gradeColor;
        nameText.text = itemName;
        statsText.text = stats;
        StartCoroutine(PlayReveal(rarity, gradeColor));
    }

    public void SkipOpening()
    {
        if (!gameObject.activeInHierarchy || resultCard.activeSelf || skipRequested) return;
        skipRequested = true;
        if (openingSoundPlaying && revealAudio) revealAudio.Stop();
    }

    private void PlayClip(AudioClip clip)
    {
        if (revealAudio && clip) revealAudio.PlayOneShot(clip);
    }

    private IEnumerator PlayReveal(EquipmentRarity rarity, Color color)
    {
        float started = Time.unscaledTime;
        openingSoundPlaying = chestDrawSound != null;
        PlayClip(chestDrawSound);
        while (!skipRequested && Time.unscaledTime - started < OpenTime)
        {
            float progress = (Time.unscaledTime - started) / OpenTime;
            float strength = Mathf.Sin(progress * Mathf.PI);
            float tilt = Mathf.Sin(progress * 5f * Mathf.PI) * strength * 2.7f;
            chestImage.rectTransform.localRotation = Quaternion.Euler(0, 0, tilt);
            yield return null;
        }

        chestImage.rectTransform.localRotation = Quaternion.identity;
        chestImage.sprite = openChest;
        openingSoundPlaying = false;
        AudioClip reward = commonSound;
        float scale = .78f;
        float alpha = .36f;
        if (rarity == EquipmentRarity.Rare)
        {
            reward = rareSound;
            scale = 1.2f;
            alpha = .74f;
        }
        else if (rarity == EquipmentRarity.Epic)
        {
            reward = epicSound;
            scale = 1.55f;
            alpha = 1f;
        }
        PlayClip(reward);
        if (glow && glow.sprite)
            StartCoroutine(PlayGlow(color, scale, alpha, rarity));

        RectTransform rect = itemIcon.rectTransform;
        Vector2 from = new Vector2(0, 22);
        Vector2 to = new Vector2(0, 140);
        rect.anchoredPosition = from;
        itemIcon.gameObject.SetActive(itemIcon.sprite != null);
        float opened = Time.unscaledTime;
        const float riseTime = .38f;
        while (!skipRequested && Time.unscaledTime - opened < riseTime)
        {
            float p = Mathf.SmoothStep(0, 1, (Time.unscaledTime - opened) / riseTime);
            rect.anchoredPosition = Vector2.Lerp(from, to, p);
            yield return null;
        }
        rect.anchoredPosition = to;
        if (skipClickArea) skipClickArea.SetActive(false);
        resultCard.SetActive(true);
    }

    private IEnumerator PlayGlow(Color color, float scale, float alpha, EquipmentRarity rarity)
    {
        glow.enabled = true;
        glow.gameObject.SetActive(true);
        float started = Time.unscaledTime;
        float peakTime = rarity == EquipmentRarity.Epic ? .22f : .18f;
        const float duration = .68f;
        while (!skipRequested && Time.unscaledTime - started < duration)
        {
            float t = Time.unscaledTime - started;
            float power = t < peakTime
                ? Mathf.SmoothStep(0, 1, t / peakTime)
                : Mathf.SmoothStep(1, .60f, (t - peakTime) / (duration - peakTime));
            if (rarity == EquipmentRarity.Epic && t > .34f)
                power += .17f * Mathf.Pow(Mathf.Sin(Mathf.PI * (t - .34f) / .34f), 2);
            SetGlow(color, scale, alpha, power);
            yield return null;
        }
        SetGlow(color, scale, alpha, .60f);
    }

    private void SetGlow(Color color, float scale, float alpha, float power)
    {
        color.a = alpha * power;
        glow.color = color;
        glow.rectTransform.localScale = Vector3.one * scale * Mathf.Lerp(.55f, 1f, power);
    }

    public void OnKeepClicked()
    {
        equipAction = null;
        gameObject.SetActive(false);
    }

    public void OnEquipClicked()
    {
        Action action = equipAction;
        OnKeepClicked();
        action?.Invoke();
    }
}
