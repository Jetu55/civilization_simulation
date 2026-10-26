using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class GameUIController : ValidatedMonoBehaviour
{
    [Inject] readonly CivilizationManager civManager;
    PanelRenderer panelRenderer;

    public RightInspectPanel InspectPanel { get; private set; }
    public CenterDetailedPanel DetailedModal { get; private set; }
    public UIInputBlocker InputBlocker { get; private set; }

    AutoTimedAction uiRefreshTimer;

    //Called by GameManager in Awake
    public void Init()
    {
        panelRenderer = GetComponent<PanelRenderer>();

        InputBlocker = new UIInputBlocker();

        InspectPanel = new RightInspectPanel();
        InspectPanel.AddCivSummaryWidget(new ResourceSummaryWidget());
        InspectPanel.AddCivSummaryWidget(new BuildingSummaryWidget());
        InspectPanel.AddCivSummaryWidget(new CitizenSummaryWidget());
        InspectPanel.AddCivSummaryWidget(new MilitarySummaryWidget());

        // 2. Középső Részletes Modal ablak felépítése
        DetailedModal = new CenterDetailedPanel();
        DetailedModal.RegisterTab("Relations", new RelationDetailedWidget(civManager));
        // Ide jöhet majd: DetailedModal.RegisterTab("Economy", new ResourceDetailedWidget());
        // DetailedModal.RegisterTab("Citizens", new CitizensDetailedWidget());

        // 3. Esemény összekötése: Ha a jobb oldali panelen rányomnak a "Detailed View" gombra, nyíljon meg a Modal!
        InspectPanel.OnRequestDetailedView += civ => DetailedModal.OpenForCivilization(civ);

        uiRefreshTimer = new AutoTimedAction(RefreshActivePanels, 0.5f, 1f, 1f);

        panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    private void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        InputBlocker.SetRoot(root);

        VisualElement rightRoot = root.Q<VisualElement>("RightInspectPanel");
        InspectPanel.BindRoot(rightRoot);

        VisualElement modalRoot = root.Q<VisualElement>("CenterDetailRoot");
        DetailedModal.BindRoot(modalRoot);
    }

    private void OnDestroy()
    {
        if (panelRenderer != null)
        {
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
        }
    }

    private void Update()
    {
        uiRefreshTimer?.Run();
    }

    private void RefreshActivePanels()
    {
        InspectPanel?.Refresh();
        DetailedModal?.Refresh();
    }
}