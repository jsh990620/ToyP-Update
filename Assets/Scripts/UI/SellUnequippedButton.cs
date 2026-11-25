using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class SellUnequippedButton : MonoBehaviour
{
    [SerializeField] private GameManager game;
    private bool editingLocks;
    private Button button;

    public void SetEditingLocks(bool editing)
    {
        editingLocks = editing;
        if (equipment != null) RefreshButton();
    }
    private EquipmentManager equipment;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private IEnumerator Connect()
    {
        button.interactable = false;
        if (!game)
        {
            Debug.LogError("SellUnequippedButton: Game 필드에 GameManager를 연결하세요.", this);
            yield break;
        }
        while (game.Equipment == null) yield return null;
        equipment = game.Equipment;
        equipment.Changed += RefreshButton;
        button.onClick.AddListener(SellAll);
        RefreshButton();
    }

    private void OnEnable() => StartCoroutine(Connect());

    private void OnDisable()
    {
        StopAllCoroutines();
        if (equipment == null) return;
        equipment.Changed -= RefreshButton;
        button.onClick.RemoveListener(SellAll);
        equipment = null;
    }

    private void RefreshButton()
    {
        if (editingLocks)
        {
            button.interactable = false;
            return;
        }
        foreach (var item in equipment.Inventory)
        {
            if (equipment.CanSell(item))
            {
                button.interactable = true;
                return;
            }
        }
        button.interactable = false;
    }

    private void SellAll()
    {
        if (!editingLocks && equipment.TrySellAllUnlocked()) game.SaveNow();
    }
}
