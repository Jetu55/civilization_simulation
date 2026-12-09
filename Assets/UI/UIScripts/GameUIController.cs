using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class GameUIController : ValidatedMonoBehaviour
{
    [Inject] CivilizationManager civManager;
    PanelRenderer panelRenderer;

    public BottomBarPanel BottomBarPanel { get; private set; }
    public RightInspectPanel InspectPanel { get; private set; }
    public CenterDetailedPanel DetailedPanel { get; private set; }
    public TopBarPanel TopBarPanel { get; private set; }
    [Inject] UIInputBlocker inputBlocker;
    [Inject] UIEvents uiEvents;

    AutoTimedAction uiRefreshTimer;

    //Called by GameManager in Awake
    public void Init(BiomeResourceCatalog catalog, List<CitizenRaceSO> raceList)
    {
        panelRenderer = GetComponent<PanelRenderer>();

        BottomBarPanel = new BottomBarPanel(uiEvents);
        BottomBarPanel.RegisterTab("Civilization", new CivilizationToolPanel(uiEvents, raceList));
        BottomBarPanel.RegisterTab("Resources", new ResourceToolPanel(uiEvents, catalog));

        InspectPanel = new RightInspectPanel(uiEvents);
        InspectPanel.AddCivSummaryWidget(new ResourceSummaryWidget());
        InspectPanel.AddCivSummaryWidget(new BuildingSummaryWidget());
        InspectPanel.AddCivSummaryWidget(new CitizenSummaryWidget());
        InspectPanel.AddCivSummaryWidget(new MilitarySummaryWidget());
        InspectPanel.RegisterEntityWidget<BuildingEntity>(new BuildingEntitySummaryWidget());
        InspectPanel.RegisterEntityWidget<ResourceEntity>(new ResourceEntitySummaryWidget());

        InspectPanel.OnRequestDetailedView += civ => DetailedPanel.OpenForCivilization(civ);

        DetailedPanel = new CenterDetailedPanel();
        DetailedPanel.RegisterTab("Relations", new RelationDetailedWidget(civManager));
        DetailedPanel.RegisterTab("Resources", new ResourceDetailedWidget());
        DetailedPanel.RegisterTab("Buildings", new BuildingDetailedWidget());

        TopBarPanel = new TopBarPanel(uiEvents);

        uiRefreshTimer = new AutoTimedAction(RefreshActivePanels, 0.5f, 1f, 1f);

        panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        inputBlocker.SetRoot(root);

        VisualElement bottomRoot = root.Q<VisualElement>("BottomToolbarPanel");
        BottomBarPanel.BindRoot(bottomRoot);

        VisualElement rightRoot = root.Q<VisualElement>("RightInspectPanel");
        InspectPanel.BindRoot(rightRoot);

        VisualElement modalRoot = root.Q<VisualElement>("CenterDetailRoot");
        DetailedPanel.BindRoot(modalRoot);

        VisualElement topBarRoot = root.Q<VisualElement>("TopBarPanel");
        TopBarPanel.BindRoot(topBarRoot);
    }

    void OnDestroy()
    {
        if (panelRenderer != null)
        {
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
        }
    }

    void Update()
    {
        uiRefreshTimer?.Run();
    }

    void RefreshActivePanels()
    {
        InspectPanel?.Refresh();
        DetailedPanel?.Refresh();
    }
}