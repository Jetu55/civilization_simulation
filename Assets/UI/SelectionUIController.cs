using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class SelectionUIController : MonoBehaviour
{
    private UIDocument uiDocument;
    private VisualElement root;
    private VisualElement panel;
    private Label titleLabel;
    private ScrollView statsScrollView;
    private Button closeButton;
    [SerializeField] GameObject blurPanel;

    private void Awake()
    {
        uiDocument = GetComponent<UIDocument>();
        root = uiDocument.rootVisualElement;

        panel = root.Q<VisualElement>("SelectionPanel");
        titleLabel = root.Q<Label>("TitleLabel");
        statsScrollView = root.Q<ScrollView>("StatsScrollView");
        closeButton = root.Q<Button>("CloseButton");

        closeButton.clicked += HidePanel;

        HidePanel();
    }

    public void ShowEntity(IGridEntity entity)
    {
        //TODO
    }

    public void ShowCivilizationSummary(Civilization civ)
    {
        //TODO
    }

    public void ShowEntityInfo(IUIDisplayCollection entity)
    {
        if (entity == null) return;
        blurPanel.SetActive(true);

        panel.style.display = DisplayStyle.Flex;

        titleLabel.text = entity.CollectionDisplayName;

        statsScrollView.Clear();

        foreach(var uiItem in entity.GetUICollection())
        {
            Dictionary<string, string> stats = uiItem.GetUIStats();
            
            if(stats != null)
            {
                VisualElement panel = new VisualElement();
                panel.style.paddingBottom = 8;
                panel.style.paddingTop = 8;
                panel.style.paddingLeft = 8;
                panel.style.paddingRight = 8;
                panel.style.backgroundColor = new StyleColor(new Color32(0, 0, 0, 200));

                panel.style.borderTopWidth = 2;
                panel.style.borderBottomWidth = 2;
                panel.style.borderLeftWidth = 2;
                panel.style.borderRightWidth = 2;

                panel.style.borderTopLeftRadius = 8;
                panel.style.borderTopRightRadius = 8;
                panel.style.borderBottomLeftRadius = 8;
                panel.style.borderBottomRightRadius = 8;

                panel.style.borderTopColor = Color.white;
                panel.style.borderBottomColor = Color.white;
                panel.style.borderLeftColor = Color.white;
                panel.style.borderRightColor = Color.white;

                panel.style.marginBottom = 8;
                foreach (var stat in stats)
                {
                    VisualElement row = new VisualElement();
                    row.style.flexDirection = FlexDirection.Row;
                    row.style.justifyContent = Justify.SpaceBetween;

                    Label keyLabel = new Label(stat.Key + "");

                    Label valueLabel = new Label(stat.Value);

                    row.Add(keyLabel);
                    row.Add(valueLabel);
                    panel.Add(row);
                }
                Label text = new Label(uiItem.DisplayName);
                statsScrollView.Add(text);
                statsScrollView.Add(panel);
            }
        }
    }

    public void HidePanel()
    {
        panel.style.display = DisplayStyle.None;
        blurPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (closeButton != null)
        {
            closeButton.clicked -= HidePanel;
        }
    }
}