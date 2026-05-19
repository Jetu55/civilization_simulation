using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements; // Ez felel a UI Toolkit-ért!

public class SelectionUIController : MonoBehaviour
{
    private UIDocument uiDocument;
    private VisualElement root;
    private VisualElement panel;
    private Label titleLabel;
    private ScrollView statsScrollView;
    private Button closeButton;

    private void Awake()
    {
        uiDocument = GetComponent<UIDocument>();
        root = uiDocument.rootVisualElement;

        // Elemek lekérdezése név alapján (olyan, mint a weben a document.getElementById)
        panel = root.Q<VisualElement>("SelectionPanel"); // Ha adtál nevet a fő konténernek
        titleLabel = root.Q<Label>("TitleLabel");
        statsScrollView = root.Q<ScrollView>("StatsScrollView");
        closeButton = root.Q<Button>("CloseButton");

        // Gomb esemény feliratkozás
        closeButton.clicked += HidePanel;

        // Alapból legyen elrejtve
        HidePanel();
    }

    public void ShowEntityInfo(IUIDisplay entity)
    {
        if (entity == null) return;

        // Panel megjelenítése (Display property állítása)
        panel.style.display = DisplayStyle.Flex;

        // Alap adatok beállítása
        titleLabel.text = entity.DisplayName;

        // Előző statisztikák törlése a ScrollView-ból
        statsScrollView.Clear();

        // Dinamikus UI generálás a dictionary alapján
        Dictionary<string, string> stats = entity.GetUIStats();
        foreach (var stat in stats)
        {
            // Létrehozunk egy vízszintes konténert
            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.justifyContent = Justify.SpaceBetween; // Két szélre rendezi a kulcsot és az értéket

            Label keyLabel = new Label(stat.Key + ":");
            keyLabel.style.color = new StyleColor(Color.white);

            Label valueLabel = new Label(stat.Value);
            valueLabel.style.fontSize = 12;

            row.Add(keyLabel);
            row.Add(valueLabel);

            statsScrollView.Add(row);
        }
    }

    public void HidePanel()
    {
        panel.style.display = DisplayStyle.None;
    }

    private void OnDestroy()
    {
        // Ne felejts el leiratkozni az eseményekről a memory leak elkerülése végett!
        if (closeButton != null)
        {
            closeButton.clicked -= HidePanel;
        }
    }
}