using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class EquipmentSlotUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private Image gradeFrame;
    [SerializeField] private GameObject equippedMark;
    [SerializeField] private GameObject selectionFrame;
    [SerializeField] private TMP_Text emptyText;
    [SerializeField] private TMP_Text slotNameText;

    public EquipmentInstance Item { get; private set; }
    public int EquippedIndex { get; private set; }
    private Action<EquipmentSlotUI> clicked;
    [SerializeField] private GameObject lockMark;
    private Button button;

    private T Child<T>(string childName) where T : Component
    {
        Transform child = transform.Find(childName);
        return child != null ? child.GetComponent<T>() : null;
    }

    private void ResolveFields()
    {
        if (!lockMark) lockMark = transform.Find("LockMark")?.gameObject;
        if (!icon) icon = Child<Image>("Icon");
        if (!gradeFrame) gradeFrame = Child<Image>("GradeFrame");
        if (!equippedMark) equippedMark = transform.Find("EquippedMark")?.gameObject;
        if (!selectionFrame) selectionFrame = transform.Find("SelectionFrame")?.gameObject;
        if (!emptyText) emptyText = Child<TMP_Text>("EmptyText");
        if (!slotNameText) slotNameText = Child<TMP_Text>("SlotNameText");
    }

    private void Reset() => ResolveFields();

    public void Bind(EquipmentInstance item, EquipmentDefinition definition, Sprite frame,
        int equippedIndex, string slotName, bool selected, Action<EquipmentSlotUI> onClick)
    {
        if (!button)
        {
            ResolveFields();
            button = GetComponent<Button>();
            button.onClick.AddListener(Click);
        }
        if (lockMark) lockMark.SetActive(item != null && item.isLocked);
        Item = item;
        EquippedIndex = equippedIndex;
        clicked = onClick;
        SetImage(icon, definition != null ? definition.icon : null);
        SetImage(gradeFrame, item != null ? frame : null);
        if (equippedMark) equippedMark.SetActive(equippedIndex < 0 && item != null && item.isEquipped);
        if (selectionFrame) selectionFrame.SetActive(selected);
        if (emptyText) emptyText.gameObject.SetActive(item == null);
        if (slotNameText) slotNameText.text = slotName;
    }

    private static void SetImage(Image image, Sprite sprite)
    {
        if (!image) return;
        image.sprite = sprite;
        image.enabled = sprite != null;
        image.gameObject.SetActive(sprite != null);
    }

    private void Click() => clicked?.Invoke(this);
}
