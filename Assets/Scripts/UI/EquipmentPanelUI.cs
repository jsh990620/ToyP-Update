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
    [SerializeField] private bool autoEquipOnDraw;
    [SerializeField] private EquipmentDrawPopup drawPopup;

    private static readonly EquipmentSlot[] Slots = {
        EquipmentSlot.Weapon, EquipmentSlot.Shield, EquipmentSlot.Helmet,
        EquipmentSlot.Armor, EquipmentSlot.Shoulders, EquipmentSlot.Cape
    };
    private static readonly string[] Names = { "무기", "방패", "투구", "갑옷", "견갑", "망토" };
    private readonly List<EquipmentSlotUI> cells = new List<EquipmentSlotUI>();
    private EquipmentInstance selectedBagItem;
    private int wornIndex;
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
        while (game.Equipment == null || game.Currency == null) yield return null;
        bound = true;
        game.Equipment.Changed += Refresh;
        game.Currency.Changed += RefreshCurrency;
        inventoryTabs.SelectionChanged += OnTab;
        drawButton.onClick.AddListener(Draw);
        equipButton.onClick.AddListener(Equip);
        sellButton.onClick.AddListener(Sell);
        Refresh();
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        if (!bound) return;
        bound = false;
        game.Equipment.Changed -= Refresh;
        game.Currency.Changed -= RefreshCurrency;
        inventoryTabs.SelectionChanged -= OnTab;
        drawButton.onClick.RemoveListener(Draw);
        equipButton.onClick.RemoveListener(Equip);
        sellButton.onClick.RemoveListener(Sell);
    }

    private void RefreshCurrency()
    {
        lampText.text = $"램프 {game.Currency.Lamps:N0}개";
        drawButton.interactable = game.Currency.Lamps > 0 &&
            game.Equipment.Inventory.Count < EquipmentManager.InventoryCapacity;
    }

    private EquipmentInstance Selected => inventoryTabs.SelectedIndex == 1
        ? game.Equipment.GetEquipped(Slots[wornIndex]) : selectedBagItem;

    private void OnTab(int index) => Refresh();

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
    }

    private void Bind(EquipmentSlotUI cell, EquipmentInstance item, int index, bool selected)
    {
        var def = game.Equipment.GetDefinition(item);
        Sprite frame = commonFrame;
        if (def != null && def.rarity == EquipmentRarity.Rare) frame = rareFrame;
        if (def != null && def.rarity == EquipmentRarity.Epic) frame = epicFrame;
        cell.Bind(item, def, frame, index, index < 0 ? "" : Names[index], selected, SelectCell);
    }

    private void SelectCell(EquipmentSlotUI cell)
    {
        if (cell.EquippedIndex < 0) selectedBagItem = cell.Item;
        else wornIndex = cell.EquippedIndex;
        Refresh();
    }

    private void ShowDetails()
    {
        var item = Selected;
        var def = game.Equipment.GetDefinition(item);
        bool canChange = def != null && !item.isEquipped;
        equipButton.interactable = sellButton.interactable = canChange;
        if (def == null)
        {
            itemNameText.text = item != null ? "장비 데이터 없음" :
                inventoryTabs.SelectedIndex == 1 ? Names[wornIndex] + " 비어 있음" : "보유 장비 없음";
            itemStatsText.text = "";
            return;
        }
        string rarity = def.rarity == EquipmentRarity.Common ? "커먼" :
            def.rarity == EquipmentRarity.Rare ? "레어" : "에픽";
        itemNameText.text = $"[{rarity}] {def.displayName}" + (item.isEquipped ? " · 착용 중" : "");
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
        // 팝업을 보는 동안 연속 입력으로 램프가 또 소모되는 걸 막는다.
        if (drawPopup && drawPopup.gameObject.activeInHierarchy)
            return;

        if (!game.Equipment.TryDraw(out var item))
        {
            itemStatsText.text = "뽑기 실패 · 램프, 보유 공간, 카탈로그 등급을 확인하세요.";
            return;
        }

        if (autoEquipOnDraw)
            game.Equipment.TryEquip(item.instanceId);

        selectedBagItem = item;
        inventoryTabs.SelectTab(0);
        Refresh();

        Canvas.ForceUpdateCanvases();
        inventoryScroll.StopMovement();
        inventoryScroll.verticalNormalizedPosition = 1f;
        game.SaveNow();

        var def = game.Equipment.GetDefinition(item);
        if (!drawPopup || def == null || autoEquipOnDraw)
            return;

        Color gradeColor = new Color32(205, 205, 205, 255);
        string gradeName = "커먼";

        if (def.rarity == EquipmentRarity.Rare)
        {
            gradeName = "레어";
            gradeColor = new Color32(201, 146, 255, 255);
        }
        else if (def.rarity == EquipmentRarity.Epic)
        {
            gradeName = "에픽";
            gradeColor = new Color32(255, 208, 72, 255);
        }

        int slotIndex = System.Array.IndexOf(Slots, def.slot);
        string slotName = slotIndex >= 0 ? Names[slotIndex] : def.slot.ToString();

        drawPopup.Show(
            def.icon,
            $"{gradeName} · {slotName}",
            def.displayName,
            itemStatsText.text,
            gradeColor,
            def.rarity,
            () =>
            {
                if (game.Equipment.TryEquip(item.instanceId))
                    game.SaveNow();
            });
    }

    private void Equip()
    {
        var item = Selected;
        if (item != null && !item.isEquipped && game.Equipment.TryEquip(item.instanceId))
            game.SaveNow();
    }

    private void Sell()
    {
        var item = Selected;
        if (item != null && game.Equipment.TrySell(item.instanceId))
            game.SaveNow();
    }
}
