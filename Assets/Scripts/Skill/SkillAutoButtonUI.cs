using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SkillAutoButtonUI : MonoBehaviour, IPointerClickHandler
{
    [Header("필수 연결")]
    [SerializeField] private SkillManager skillManager;
    [SerializeField] private Button autoButton;
    [SerializeField] private TextMeshProUGUI labelText;

    [Header("테두리 노란빛 연출")]
    [SerializeField] private RectTransform glowRing;
    [SerializeField] private float rotateSpeed = 180f;
    [SerializeField, Range(0.05f, 0.3f)] private float ringThickness = 0.097f;
    [SerializeField, Range(0.1f, 1f)] private float activeFillAmount = 0.22f;

    [Header("상태별 색상")]
    [SerializeField] private Color activeRingColor = new Color(1f, 0.85f, 0.15f, 1f);
    [SerializeField] private Color inactiveRingColor = new Color(0.65f, 0.65f, 0.65f, 0.75f);
    [SerializeField] private Color activeTextColor = new Color(1f, 1f, 1f, 1f);
    [SerializeField] private Color inactiveTextColor = new Color(0.85f, 0.85f, 0.85f, 0.9f);

    private Image glowRingImage;
    private bool isAutoActive;

    private void Awake()
    {
        if (glowRing != null && glowRing.TryGetComponent(out glowRingImage))
        {
            glowRingImage.sprite = CreateHollowRingSprite(128, ringThickness);
        }
    }

    private void Start()
    {
        if (skillManager == null)
            skillManager = FindFirstObjectByType<SkillManager>();

        if (skillManager == null)
            Debug.LogError("[SkillAutoButtonUI] SkillManager를 찾을 수 없습니다!");

        if (autoButton == null)
            Debug.LogError("[SkillAutoButtonUI] AutoButton이 연결되지 않았습니다!");

        if (autoButton != null && skillManager != null)
        {
            autoButton.onClick.AddListener(OnAutoButtonClicked);
            Debug.Log("[SkillAutoButtonUI] 초기화 및 버튼 리스너 연결 완료");
        }

        if (skillManager != null)
        {
            skillManager.AutoModeChanged += RefreshUI;
            RefreshUI(skillManager.isAutoMode);
        }
    }

    // 마우스/터치 Raycast가 실제로 이 오브젝트에 도달했는지 확인용
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log($"[SkillAutoButtonUI] 포인터 클릭 감지됨! (Interactable: {(autoButton != null && autoButton.interactable)})");
    }

    private void OnAutoButtonClicked()
    {
        Debug.Log("[SkillAutoButtonUI] Button.onClick 실행 -> ToggleAutoMode 호출");
        skillManager.ToggleAutoMode();
    }

    private void Update()
{
    if (isAutoActive && glowRing != null)
    {
        glowRing.Rotate(0f, 0f, -rotateSpeed * Time.deltaTime);
    }
}

    private void RefreshUI(bool isAuto)
    {
        isAutoActive = isAuto;
        Debug.Log($"[SkillAutoButtonUI] UI 갱신 -> 현재 오토 모드: {(isAuto ? "ON" : "OFF")}");

        if (glowRing != null)
            glowRing.gameObject.SetActive(isAuto);

        if (glowRingImage != null)
        {
            glowRingImage.color = activeRingColor;
            glowRingImage.fillAmount = activeFillAmount;
        }

        if (labelText != null)
        {
            labelText.text = "AUTO";
            labelText.color = isAuto ? activeTextColor : inactiveTextColor;
        }
    }

    private Sprite CreateHollowRingSprite(int size, float thicknessRatio)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;

        float center = (size - 1) * 0.5f;
        float outerRadius = size * 0.48f;
        float innerRadius = outerRadius * (1f - thicknessRatio);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                float outerAlpha = Mathf.Clamp01(outerRadius - dist + 1f);
                float innerAlpha = Mathf.Clamp01(dist - innerRadius + 1f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, outerAlpha * innerAlpha));
            }
        }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
    }

    private void OnDestroy()
    {
        if (autoButton != null)
            autoButton.onClick.RemoveListener(OnAutoButtonClicked);

        if (skillManager != null)
            skillManager.AutoModeChanged -= RefreshUI;
    }
}