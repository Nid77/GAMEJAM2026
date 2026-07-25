using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class TabManager : MonoBehaviour
{
    [System.Serializable]
    public class Tab
    {
        public Button button;
        public GameObject panel;
    }

    [SerializeField] private List<Tab> tabs;

    public static TabManager Instance;
    public static Tab CurrentTab { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {

        foreach (var tab in tabs)
        {
            Tab capturedTab = tab;
            tab.button.onClick.AddListener(() => ShowTab(capturedTab));
        }

        ShowTab(tabs[0]);
    }

    private void ShowTab(Tab selected)
    {
        CurrentTab = selected;
        foreach (var tab in tabs){
            
            if (tab == selected){
                tab.panel.Show();
                tab.button.interactable = false;
            }
            else{
                tab.panel.Hide();
                tab.button.interactable = true;
            }

        }
            
    }

    public static void ShowFirstTab()
    {
        Instance.ShowTab(Instance.tabs[0]);
    }
}