using UnityEngine;

public class GameManager : ValidatedMonoBehaviour, IDIInitializer
{
    [Inject] ILogger logger;
    [Header("Controller References")]
    [Inject] WorldController worldController;
    [Inject] PlayerController playerController;
    [Inject] CivilizationManager civilizationManager;
    //[Inject] CitizenVisualizer citizenVisualizer;
    [Inject] BuildingVisualizer buildingVisualizer;

    [Header("References")]
    [SerializeField] GameSettings gameSettings;
    [SerializeField] Transform civParentHolder;
    [SerializeField] DayNightCycle dayNightCycle;

    GridEvents gridEvents = new GridEvents();
    GameEvents gameEvents = new GameEvents();

    public object[] InitializeDI()
    {
        return new object[]
        {
            gridEvents,
            gameEvents,
            new Logger(),
        };
    }

    protected override void Awake_()
    {
        SpatialEntityRegistry registry = new SpatialEntityRegistry(gridEvents);

        worldController.Init();
        playerController.Init(worldController, gameSettings.ControlsSettings);
        dayNightCycle.Init(gameSettings.VisualSettings, gameEvents);

        IPathFinding pathFinding = new GreedyPathFinding(worldController.GridSystem);

        buildingVisualizer.Init(worldController.GridSize);
        civilizationManager.Init(worldController.GridSystem, worldController.GridSize, registry, pathFinding, civParentHolder);
    }
}
