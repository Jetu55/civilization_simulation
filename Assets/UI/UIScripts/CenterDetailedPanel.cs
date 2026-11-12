using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CenterDetailedPanel : UIPanelBase
{
    Label windowTitle;
    VisualElement tabButtonsContainer;
    VisualElement tabContentContainer;
    VisualElement contentPanel;

    readonly Dictionary<string, ICivUIWidget> tabs = new();
    ICivUIWidget activeTabWidget;
    Civilization boundCiv;

    protected override void OnBuildUI()
    {
        contentPanel = Root.Q<VisualElement>("CenterDetailPanel");
        if(contentPanel == null) Debug.LogError("[CenterDetailPanel] contentPanel is null");
        contentPanel.Clear();

        VisualElement header = new VisualElement { style = { flexDirection = FlexDirection.Row, justifyContent = Justify.SpaceBetween } };
        windowTitle = new Label("Civilization Details");
        windowTitle.AddToClassList("h2");

        Button closeBtn = new Button(Hide) { text = "X" };
        header.Add(windowTitle);
        header.Add(closeBtn);
        contentPanel.Add(header);

        tabButtonsContainer = new VisualElement { style = { flexDirection = FlexDirection.Row, marginBottom = 12 } };
        tabContentContainer = new VisualElement { style = { flexGrow = 1 } };

        contentPanel.Add(tabButtonsContainer);
        contentPanel.Add(tabContentContainer);

        foreach (var kvp in tabs)
        {
            BuildTabElement(kvp.Key, kvp.Value);
        }

        Hide();
    }

    public void RegisterTab(string tabName, ICivUIWidget detailedWidget)
    {
        tabs[tabName] = detailedWidget;
        if (tabContentContainer != null)
        {
            BuildTabElement(tabName, detailedWidget);
        }
    }

    private void BuildTabElement(string tabName, ICivUIWidget detailedWidget)
    {
        detailedWidget.ViewRoot.style.display = DisplayStyle.None;
        tabContentContainer.Add(detailedWidget.ViewRoot);

        Button tabBtn = new Button(() => SelectTab(tabName)) { text = tabName };
        tabButtonsContainer.Add(tabBtn);
    }

    public void OpenForCivilization(Civilization civ)
    {
        if (civ == null) return;
        boundCiv = civ;
        windowTitle.text = $"{civ.Name} - Detailed Overview";

        Show();

        if (activeTabWidget == null && tabs.Count > 0)
        {
            foreach (var key in tabs.Keys)
            {
                SelectTab(key);
                break;
            }
        }
        else if (activeTabWidget != null)
        {
            activeTabWidget.Bind(boundCiv);
        }
    }

    private void SelectTab(string tabName)
    {
        if (!tabs.TryGetValue(tabName, out ICivUIWidget nextWidget)) return;

        if (activeTabWidget != null)
        {
            activeTabWidget.Unbind();
            activeTabWidget.ViewRoot.style.display = DisplayStyle.None;
        }

        activeTabWidget = nextWidget;
        activeTabWidget.ViewRoot.style.display = DisplayStyle.Flex;

        if (boundCiv != null)
        {
            activeTabWidget.Bind(boundCiv);
        }
    }

    public override void Refresh()
    {
        if (IsVisible && boundCiv != null && activeTabWidget != null)
        {
            activeTabWidget.Refresh();
        }
    }

    protected override void OnHide()
    {
        activeTabWidget?.Unbind();
        boundCiv = null;
    }
}