using UnityEngine;

public class GameManager : MonoBehaviour
{
    ILogger logger;
    [Header("Controller References")]
    [SerializeField] WorldController worldController;
    [SerializeField] PlayerController playerController;
    [SerializeField] CivilizationManager civilizationManager;
    [SerializeField] CitizenVisualizer citizenVisualizer;
    [SerializeField] BuildingVisualizer buildingVisualizer;

    [Header("References")]
    [SerializeField] GameSettings gameSettings;
    [SerializeField] Transform civParentHolder;
    [SerializeField] DayNightCycle dayNightCycle;

    void Awake()
    {
        GridEvents gridEvents = new GridEvents();
        GameEvents gameEvents = new GameEvents();
        SpatialEntityRegistry registry = new SpatialEntityRegistry(gridEvents);
        logger = new Logger();

        worldController.Init(logger, gridEvents);
        playerController.Init(logger, worldController, gameSettings.ControlsSettings);
        dayNightCycle.Init(gameSettings.VisualSettings, gameEvents);

        IPathFinding pathFinding = new GreedyPathFinding(worldController.GridSystem);

        buildingVisualizer.Init(gridEvents, worldController.GridSize);
        civilizationManager.Init(worldController.GridSystem, gridEvents, worldController.GridSize, registry, pathFinding, civParentHolder, logger);

        citizenVisualizer.Init(civilizationManager);
    }
}
