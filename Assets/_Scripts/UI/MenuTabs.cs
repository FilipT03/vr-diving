using System.Collections.Generic;
using UnityEngine;

public class MenuTabs : MonoBehaviour
{
    [SerializeField] private List<GameObject> tabHolders;
    [SerializeField] private List<GazeButton> tabButtons;
    private int currentTab = 0;
    private Color startColor;

    private void Start()
    {
        foreach (var tab in tabHolders)
            tab.SetActive(false);
        tabHolders[0].SetActive(true);
        tabButtons[0].ApplyHold();
    }

    public void SwitchTab(int tab)
    {
        if (currentTab == tab)
            return;
        if (tab > tabHolders.Count)
            return;
        tabHolders[currentTab].SetActive(false);
        tabHolders[tab].SetActive(true);
        tabButtons[currentTab].ResetHold();
        tabButtons[tab].ApplyHold();
        currentTab = tab;
    }

    public void ChangeTabBy(int value)
    {
        int newTab = currentTab + value;
        if (newTab < 0)
            newTab += tabHolders.Count;
        newTab %= tabHolders.Count;
        SwitchTab(newTab);
    }
}
