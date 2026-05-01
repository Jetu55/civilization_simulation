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
    [SerializeField] ControlsSettings settings;
    [SerializeField] Transform civParentHolder;

    void Awake()
    {
        GridEvents gridEvents = new GridEvents();
        SpatialEntityRegistry registry = new SpatialEntityRegistry(gridEvents);
        logger = new Logger();

        worldController.Init(logger, gridEvents);
        playerController.Init(logger, worldController, settings);

        IPathFinding pathFinding = new GreedyPathFinding(worldController.GridSystem);

        buildingVisualizer.Init(gridEvents, worldController.GridSize);
        civilizationManager.Init(worldController.GridSystem, gridEvents, worldController.GridSize, registry, pathFinding, civParentHolder, logger);

        citizenVisualizer.Init(civilizationManager);
    }
}
