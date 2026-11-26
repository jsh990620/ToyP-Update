using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentPanelUI : MonoBehaviour
{
    [SerializeField] private GameManager game;
    [SerializeField] private TabManager inventoryTabs;
    [SerializeField] private ScrollRect inventoryScroll;
    [SerializeField] private EquipmentSlotUI itemPrefab;
    [Tooltip("무기, 방패, 투구, 갑옷, 견갑, 망토 순서")]
    [SerializeField] private EquipmentSlotUI[] wornSlots = new EquipmentSlotUI[6];
    [SerializeField] private Sprite commonFrame, rareFrame, epicFrame;
    [SerializeField] private TMP_Text lampText, itemNameText, itemStatsText;
    [SerializeField] private Button drawButton, equipButton, sellButton;
    [SerializeField] private Button lockButton;
    [SerializeField] private TMP_Text lockButtonText;
    [SerializeField] private bool autoEquipOnDraw;

    [SerializeField] private EquipmentDrawPopup drawPopup;

    [Header("부위별 교체 창")]
    [SerializeField] private RectTransform pickerOverlay;
    [SerializeField] private RectTransform slotPickerPanel;
    [SerializeField] private ScrollRect pickerScroll;
    [SerializeField] private TMP_Text pickerTitle;
    [Tooltip("선택 사항. 해당 부위 장비가 없을 때 표시할 안내 문구")]
    [SerializeField] private TMP_Text pickerEmptyText;
    private readonly List<EquipmentSlotUI> pickerCells = new List<EquipmentSlotUI>();

    private static readonly EquipmentSlot[] Slots = {
        EquipmentSlot.Weapon, EquipmentSlot.Shield, EquipmentSlot.Helmet,
        EquipmentSlot.Armor, EquipmentSlot.Shoulders, EquipmentSlot.Cape
    };
    private static readonly string[] Names = { "무기", "방패", "투구", "갑옷", "견갑", "망토" };
    private readonly List<EquipmentSlotUI> cells = new List<EquipmentSlotUI>();
    private EquipmentInstance selectedBagItem;
    private int wornIndex;
    [SerializeField] private SellUnequippedButton bulkSell;
    private bool editingLocks;
    private bool bound;

    private void OnEnable() => StartCoroutine(Connect());

    private IEnumerator Connect()
    {
        if (!game || !inventoryTabs || !inventoryScroll || !inventoryScroll.content || !itemPrefab ||
            !drawButton || !equipButton || !sellButton || !lampText || !itemNameText || !itemStatsText ||
            wornSlots.Length != Slots.Length || System.Array.Exists(wornSlots, slot => !slot))
        {
            Debug.LogError("EquipmentPanelUI: Game, 탭, ScrollRect와 Content, 프리팹, 착용 6칸, 버튼과 텍스트를 연결하세요.", this);
            yield break;
        }
        if (!bulkSell) bulkSell = GetComponentInChildren<SellUnequippedButton>(true);
        CloseSlotPicker();
        while (game.Equipment == null || game.Currency == null) yield return null;
        bound = true;
        game.Equipment.Changed += Refresh;
        game.Currency.Changed += RefreshCurrency;
        inventoryTabs.SelectionChanged += OnTab;
        drawButton.onClick.AddListener(Draw);
        equipButton.onClick.AddListener(Equip);
        sellButton.onClick.AddListener(Sell);
        if (lockButton) lockButton.onClick.AddListener(ToggleLockMode);
        Refresh();
    }

    private void OnDisable()
    {
        CloseSlotPicker();
        editingLocks = false;
        if (bulkSell) bulkSell.SetEditingLocks(false);
        StopAllCoroutines();
        if (!bound) return;
        bound = false;
        game.Equipment.Changed -= Refresh;
        game.Currency.Changed -= RefreshCurrency;
        inventoryTabs.SelectionChanged -= OnTab;
        drawButton.onClick.RemoveListener(Draw);
        equipButton.onClick.RemoveListener(Equip);
        sellButton.onClick.RemoveListener(Sell);
        if (lockButton) lockButton.onClick.RemoveListener(ToggleLockMode);
    }

    private void RefreshCurrency()
    {
        lampText.text = $"램프 {game.Currency.Lamps:N0}개";
        drawButton.interactable = !editingLocks && game.Currency.Lamps > 0 &&
            game.Equipment.Inventory.Count < EquipmentManager.InventoryCapacity;
    }

    private EquipmentInstance Selected => inventoryTabs.SelectedIndex == 1
        ? game.Equipment.GetEquipped(Slots[wornIndex]) : selectedBagItem;

    private void OnTab(int index)
    {
        CloseSlotPicker();
        Refresh();
    }

    private void Refresh()
    {
        var bag = game.Equipment.Inventory;
        bool found = false;
        foreach (var item in bag)
            if (item == selectedBagItem) found = true;
        if (!found) selectedBagItem = bag.Count > 0 ? bag[bag.Count - 1] : null;

        while (cells.Count < bag.Count)
            cells.Add(Instantiate(itemPrefab, inventoryScroll.content, false));

        for (int i = 0; i < cells.Count; i++)
        {
            cells[i].gameObject.SetActive(i < bag.Count);
            if (i >= bag.Count) continue;
            var item = bag[bag.Count - 1 - i];
            Bind(cells[i], item, -1, item == selectedBagItem);
        }
        int occupied = 0;
        for (int i = 0; i < wornSlots.Length; i++)
        {
            var item = game.Equipment.GetEquipped(Slots[i]);
            if (item != null) occupied++;
            Bind(wornSlots[i], item, i, wornIndex == i);
        }
        inventoryTabs.SetLabel(0, $"보유 장비 {bag.Count}/{EquipmentManager.InventoryCapacity}");
        inventoryTabs.SetLabel(1, $"착용 장비 {occupied}/{Slots.Length}");
        RefreshCurrency();
        ShowDetails();
        if (pickerOverlay && pickerOverlay.gameObject.activeSelf && pickerScroll && pickerScroll.content) RefreshPicker();
    }

    private void Bind(EquipmentSlotUI cell, EquipmentInstance item, int index, bool selected, System.Action<EquipmentSlotUI> click = null)
    {
        var def = game.Equipment.GetDefinition(item);
        Sprite frame = commonFrame;
        if (def != null && def.rarity == EquipmentRarity.Rare) frame = rareFrame;
        if (def != null && def.rarity == EquipmentRarity.Epic) frame = epicFrame;
        int slotIndex = index;
        if (slotIndex < 0 && def != null) slotIndex = System.Array.IndexOf(Slots, def.slot);
        string slotName = slotIndex >= 0 ? Names[slotIndex] : "";
        cell.Bind(item, def, frame, index, slotName, selected, click ?? SelectCell);
    }

    private void SelectCell(EquipmentSlotUI cell)
    {
        if (editingLocks)
        {
            var target = cell.Item;
            if (target != null && game.Equipment.ToggleLock(target.instanceId))
                game.SaveNow();
            return;
        }
        if (cell.EquippedIndex < 0)
        {
            selectedBagItem = cell.Item;
            Refresh();
            return;
        }
        wornIndex = cell.EquippedIndex;
        Refresh();
        if (!pickerOverlay || !slotPickerPanel || !pickerScroll || !pickerScroll.content)
        {
            Debug.LogWarning("교체 창의 Picker Overlay, Slot Picker Panel, Picker Scroll과 Content를 연결하세요.", this);
            return;
        }
        pickerOverlay.gameObject.SetActive(true);
        slotPickerPanel.gameObject.SetActive(true);
        RefreshPicker();
        Canvas.ForceUpdateCanvases();
        PositionPicker((RectTransform)cell.transform);
        pickerScroll.StopMovement();
        pickerScroll.verticalNormalizedPosition = 1f;
    }

    private void PositionPicker(RectTransform slot)
    {
        var corners = new Vector3[4];
        slot.GetWorldCorners(corners);
        Vector3 low = pickerOverlay.InverseTransformPoint(corners[0]);
        Vector3 high = pickerOverlay.InverseTransformPoint(corners[2]);
        Rect area = pickerOverlay.rect;
        Rect panel = slotPickerPanel.rect;
        const float gap = 8f;
        float x = high.x + gap - panel.xMin;
        if (x + panel.xMax > area.xMax - gap)
            x = low.x - gap - panel.xMax;
        float y = (low.y + high.y) * 0.5f - panel.center.y;
        slotPickerPanel.localPosition = new Vector3(
            Mathf.Clamp(x, area.xMin + gap - panel.xMin, area.xMax - gap - panel.xMax),
            Mathf.Clamp(y, area.yMin + gap - panel.yMin, area.yMax - gap - panel.yMax), 0);
    }

    private void RefreshPicker()
    {
        var bag = game.Equipment.Inventory;
        int count = 0;
        for (int i = bag.Count - 1; i >= 0; i--)
        {
            var item = bag[i];
            var def = game.Equipment.GetDefinition(item);
            if (def == null || def.slot != Slots[wornIndex]) continue;
            if (count == pickerCells.Count)
                pickerCells.Add(Instantiate(itemPrefab, pickerScroll.content, false));
            var cell = pickerCells[count++];
            cell.gameObject.SetActive(true);
            Bind(cell, item, -1, item.isEquipped, EquipFromPicker);
        }
        for (int i = count; i < pickerCells.Count; i++)
            pickerCells[i].gameObject.SetActive(false);
        string title = Names[wornIndex] + " 교체";
        if (pickerTitle)
            pickerTitle.text = count == 0 && !pickerEmptyText ? title + "\n보유 장비 없음" : title;
        if (pickerEmptyText)
        {
            pickerEmptyText.text = "보유 중인 " + Names[wornIndex] + " 장비가 없습니다.";
            pickerEmptyText.gameObject.SetActive(count == 0);
        }
    }

    private void EquipFromPicker(EquipmentSlotUI cell)
    {
        var item = cell.Item;
        if (item == null) return;

        bool changed = item.isEquipped
            ? game.Equipment.TryUnequip(item.instanceId)
            : game.Equipment.TryEquip(item.instanceId);

        if (!changed) return;

        game.SaveNow();
        CloseSlotPicker();
    }

    public void CloseSlotPicker()
    {
        if (pickerOverlay) pickerOverlay.gameObject.SetActive(false);
    }

    private void ShowDetails()
    {
        var item = Selected;
        var def = game.Equipment.GetDefinition(item);
        bool canChange = def != null && !item.isEquipped;
        equipButton.interactable = !editingLocks && canChange;
        sellButton.interactable = !editingLocks && game.Equipment.CanSell(item);
        if (lockButton) lockButton.interactable = editingLocks || game.Equipment.Inventory.Count > 0;
        if (lockButtonText) lockButtonText.text = editingLocks ? "완료" : "잠금";
        if (editingLocks)
        {
            itemNameText.text = "장비 잠금 편집";
            itemStatsText.text = "슬롯을 눌러 잠금 또는 해제하세요.";
            return;
        }
        if (def == null)
        {
            itemNameText.text = item != null ? "장비 데이터 없음" :
                inventoryTabs.SelectedIndex == 1 ? Names[wornIndex] + " 비어 있음" : "보유 장비 없음";
            itemStatsText.text = "";
            return;
        }
        string rarity = def.rarity == EquipmentRarity.Common ? "커먼" :
            def.rarity == EquipmentRarity.Rare ? "레어" : "에픽";
        itemNameText.text = $"[{rarity}] {def.displayName}" + (item.isEquipped ? " · 착용 중" : "") + (item.isLocked ? " · 잠금" : "");
        itemStatsText.text = $"공격 +{item.bonusAttack}   체력 +{item.bonusHp}";
        if (!item.isEquipped)
        {
            var current = game.Equipment.GetEquipped(def.slot);
            int attack = item.bonusAttack - (current?.bonusAttack ?? 0);
            int hp = item.bonusHp - (current?.bonusHp ?? 0);
            itemStatsText.text += $"\n현재 장착 대비   공격 {attack:+#;-#;0}   체력 {hp:+#;-#;0}";
        }
    }

    private void Draw()
    {
        if (drawPopup && drawPopup.gameObject.activeInHierarchy) return;
        if (!game.Equipment.TryDraw(out var item))
        {
            itemStatsText.text = "뽑기 실패 · 램프, 보유 공간, 카탈로그 등급을 확인하세요.";
            return;
        }
        if (autoEquipOnDraw) game.Equipment.TryEquip(item.instanceId);
        selectedBagItem = item;
        inventoryTabs.SelectTab(0);
        Refresh();
        Canvas.ForceUpdateCanvases();
        inventoryScroll.StopMovement();
        inventoryScroll.verticalNormalizedPosition = 1f;
        game.SaveNow();
        var def = game.Equipment.GetDefinition(item);
        if (autoEquipOnDraw || !drawPopup || def == null) return;
        string rarity = "커먼";
        Color color = new Color32(205, 205, 205, 255);
        if (def.rarity == EquipmentRarity.Rare)
        {
            rarity = "레어";
            color = new Color32(201, 146, 255, 255);
        }
        else if (def.rarity == EquipmentRarity.Epic)
        {
            rarity = "에픽";
            color = new Color32(255, 208, 72, 255);
        }
        int index = System.Array.IndexOf(Slots, def.slot);
        string slotName = index >= 0 ? Names[index] : def.slot.ToString();
        drawPopup.Show(def.icon, rarity + " · " + slotName, def.displayName, itemStatsText.text,
            color, def.rarity, () => {
                if (game.Equipment.TryEquip(item.instanceId)) game.SaveNow();
            });
    }

    private void Equip()
    {
        var item = Selected;
        if (item != null && !item.isEquipped && game.Equipment.TryEquip(item.instanceId))
            game.SaveNow();
    }

    private void ToggleLockMode()
    {
        editingLocks = !editingLocks;
        CloseSlotPicker();
        if (bulkSell) bulkSell.SetEditingLocks(editingLocks);
        Refresh();
    }

    private void Sell()
    {
        var item = Selected;
        if (item != null && game.Equipment.TrySell(item.instanceId))
            game.SaveNow();
    }
}
