using UnityEngine;
using UnityEngine.UI;

public class TabButton : MonoBehaviour
{
    [SerializeField] private GameObject normal;
    [SerializeField] private GameObject select;

    private Button button;
    private TabManager manager;
    private int tabIndex;

    public void Initialize(TabManager manager, int index)
    {
        this.manager = manager;
        tabIndex = index;

        button = GetComponent<Button>();
        button.onClick.AddListener(() => manager.SelectTab(tabIndex));
    }

    public void SetSelected(bool isSelected)
    {
        normal.SetActive(!isSelected);
        select.SetActive(isSelected);
    }
}