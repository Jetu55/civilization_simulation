using System.Collections.Generic;
using UnityEngine.UIElements;

public class CenterDetailedModal : UIPanelBase
{
    private readonly Label windowTitle;
    private readonly VisualElement tabButtonsContainer;
    private readonly VisualElement tabContentContainer;

    private readonly Dictionary<string, ICivUIWidget> tabs = new();
    private ICivUIWidget activeTabWidget;
    private Civilization boundCiv;

    public CenterDetailedModal(VisualElement root) : base(root)
    {
        VisualElement header = new VisualElement { style = { flexDirection = FlexDirection.Row, justifyContent = Justify.SpaceBetween } };
        windowTitle = new Label("Civilization Details");
        Button closeBtn = new Button(Hide) { text = "Close [X]" };
        header.Add(windowTitle);
        header.Add(closeBtn);
        Root.Add(header);

        tabButtonsContainer = new VisualElement { style = { flexDirection = FlexDirection.Row } };
        tabContentContainer = new VisualElement { style = { flexGrow = 1 } };

        Root.Add(tabButtonsContainer);
        Root.Add(tabContentContainer);
    }

    public void RegisterTab(string tabName, ICivUIWidget detailedWidget)
    {
        tabs[tabName] = detailedWidget;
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