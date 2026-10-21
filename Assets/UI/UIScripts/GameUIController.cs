using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class GameUIManager : ValidatedMonoBehaviour
{
    [SerializeField] CivilizationManager civManager;
    private UIDocument uiDocument;

    public RightInspectPanel InspectPanel { get; private set; }
    public CenterDetailedModal DetailedModal { get; private set; }
    public UIInputBlocker InputBlocker { get; private set; }

    private AutoTimedAction uiRefreshTimer;

    protected override void Awake_()
    {
        uiDocument = GetComponent<UIDocument>();
        InputBlocker = new UIInputBlocker(uiDocument);
    }

    private void Start()
    {
        VisualElement root = uiDocument.rootVisualElement;

        // 1. Jobb oldali Inspect panel felépítése
        VisualElement rightRoot = root.Q<VisualElement>("RightInspectPanel");
        InspectPanel = new RightInspectPanel(rightRoot);
        InspectPanel.AddCivSummaryWidget(new ResourceSummaryWidget());
        // Ide jöhet majd: InspectPanel.AddSummaryWidget(new CivStatsSummaryWidget());

        // 2. Középső Részletes Modal ablak felépítése
        VisualElement modalRoot = root.Q<VisualElement>("CenterDetailedModal");
        DetailedModal = new CenterDetailedModal(modalRoot);
        DetailedModal.RegisterTab("Relations", new RelationDetailedWidget(civManager));
        // Ide jöhet majd: DetailedModal.RegisterTab("Economy", new ResourceDetailedWidget());
        // DetailedModal.RegisterTab("Citizens", new CitizensDetailedWidget());

        // 3. Esemény összekötése: Ha a jobb oldali panelen rányomnak a "Detailed View" gombra, nyíljon meg a Modal!
        InspectPanel.OnRequestDetailedView += civ => DetailedModal.OpenForCivilization(civ);

        // 4. 0.25 másodperces UI frissítő timer (4 FPS a szövegeknek bőven elég és 0 terhelés)
        uiRefreshTimer = new AutoTimedAction(RefreshActivePanels, 0.25f, 1f, 1f);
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