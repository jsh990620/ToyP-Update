using System;
using TMPro;
using UnityEngine;

public class TabManager : MonoBehaviour
{
    [SerializeField] private TabButton[] tabButtons;
    [SerializeField] private GameObject[] tabPanels;

    public int SelectedIndex { get; private set; }
    public event Action<int> SelectionChanged;
    private TMP_Text[][] labels;

    // Focus / Nomal 양쪽 텍스트를 같이 바꾼다.
    public void SetLabel(int index, string value)
    {
        if (labels == null) labels = new TMP_Text[tabButtons.Length][];
        if (labels[index] == null)
            labels[index] = tabButtons[index].GetComponentsInChildren<TMP_Text>(true);
        foreach (var label in labels[index])
            if (label.text != value) label.text = value;
    }

    private void Start()
    {
        for (int i = 0; i < tabButtons.Length; i++)
        {
            tabButtons[i].Initialize(this, i);
        }

        SelectTab(SelectedIndex);
    }

    public void SelectTab(int index)
    {
        SelectedIndex = index;
        for (int i = 0; i < tabButtons.Length; i++)
        {
            bool isSelected = (i == index);

            tabButtons[i].SetSelected(isSelected);
            tabPanels[i].SetActive(isSelected);
        }
        SelectionChanged?.Invoke(index);
    }
}
