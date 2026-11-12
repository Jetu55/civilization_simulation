using System.Collections.Generic;
using UnityEngine.UIElements;
using System;

public class BottomBarPanel : UIPanelBase
{
    VisualElement tabButtonsContainer;
    VisualElement tabContentContainer;

    ContentPanelBase activeTabContent;

    string toolText;
    Label toolLabel;

    readonly Dictionary<string, ContentPanelBase> tabs = new();

    readonly UIEvents uiEvents;

    public BottomBarPanel(UIEvents uiEvents)
    {
        this.uiEvents = uiEvents ?? throw new ArgumentNullException(nameof(uiEvents));

        uiEvents.PlayerTool.PlayerToolChanged += OnPlayerToolChanged;
    }

    protected override void OnBuildUI()
    {
        Root.Clear();

        VisualElement header = new VisualElement();
        header.AddToClassList("bottom-bar-header");
        Root.Add(header);

        Label title = new Label("Player Tools");
        title.AddToClassList("h3");
        header.Add(title);

        toolLabel = new Label(toolText);
        toolLabel.AddToClassList("bottom-bar-tool-label");
        header.Add(toolLabel);

        VisualElement contentPanel = new VisualElement();
        contentPanel.AddToClassList("bottom-bar-content-panel");
        Root.Add(contentPanel);

        VisualElement buttonBar = new VisualElement();
        buttonBar.AddToClassList("bottom-bar-buttons-bar");
        Root.Add(buttonBar);

        tabButtonsContainer = new VisualElement { style = { flexDirection = FlexDirection.Row } };
        tabContentContainer = new VisualElement { style = { } };

        buttonBar.Add(tabButtonsContainer);
        contentPanel.Add(tabContentContainer);

        foreach (var kvp in tabs)
        {
            BuildTabElement(kvp.Key, kvp.Value);
        }
    }

    public void RegisterTab(string tabName, ContentPanelBase tabContent)
    {
        tabs[tabName] = tabContent;
        if (tabContentContainer != null)
        {
            BuildTabElement(tabName, tabContent);
        }
    }

    private void BuildTabElement(string tabName, ContentPanelBase tabContent)
    {
        tabContent.style.display = DisplayStyle.None;
        tabContentContainer.Add(tabContent);

        Button tabBtn = new Button(() => SelectTab(tabName)) { text = tabName };
        tabButtonsContainer.Add(tabBtn);
    }

    private void SelectTab(string tabName)
    {
        if (!tabs.TryGetValue(tabName, out ContentPanelBase nextTabContent)) return;

        uiEvents.ButtonActions.InvokeToolResetButtonPressed();

        activeTabContent?.Hide();

        activeTabContent = nextTabContent;
        activeTabContent.Show();
    }

    void OnPlayerToolChanged(IPlayerTool tool)
    {
        toolText = tool.ToolName;
        if(toolLabel != null)
        {
            toolLabel.text = toolText;
        }
    }
}
