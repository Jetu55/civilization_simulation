using UnityEngine;

public class GameManager : MonoBehaviour
{
    ILogger logger;
    [Header("Controller References")]
    [SerializeField] WorldController worldController;
    [SerializeField] PlayerController playerController;
    [SerializeField] CivilizationAIController civilizationController;
    [SerializeField] CitizenVisualizer citizenVisualizer;

    [Header("References")]
    [SerializeField] ControlsSettings settings;

    void Awake()
    {
        GridEvents gridEvents = new GridEvents();
        SpatialEntityRegistry registry = new SpatialEntityRegistry(gridEvents);
        logger = new Logger();
        worldController.Init(logger, gridEvents);
        playerController.Init(logger, worldController, settings);
        civilizationController.Init(worldController.GridSystem, registry, worldController.GridSize, gridEvents);
        citizenVisualizer.Init(civilizationController);
    }
}
