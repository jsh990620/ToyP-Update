using UnityEngine;

public class TabManager : MonoBehaviour
{
    [SerializeField] private TabButton[] tabButtons;
    [SerializeField] private GameObject[] tabPanels;

    private void Start()
    {
        for (int i = 0; i < tabButtons.Length; i++)
        {
            tabButtons[i].Initialize(this, i);
        }

        SelectTab(0);
    }

    public void SelectTab(int index)
    {
        for (int i = 0; i < tabButtons.Length; i++)
        {
            bool isSelected = (i == index);

            tabButtons[i].SetSelected(isSelected);
            tabPanels[i].SetActive(isSelected);
        }
    }
}