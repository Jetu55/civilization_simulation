using UnityEngine;

public class GameManager : MonoBehaviour
{
    ILogger logger;
    [Header("Controller References")]
    [SerializeField] WorldController worldController;
    [SerializeField] PlayerController playerController;
    [SerializeField] CivilizationManager civilizationManager;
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

        IPathFinding pathFinding = new GreedyPathFinding(worldController.GridSystem);

        civilizationManager.Init(worldController.GridSystem, gridEvents, worldController.GridSize, registry, pathFinding);

        //Itt van hogy konkrét CitizenManagert kér, de ilyen már nincs mert központilag vannak kezelve a civilizationManagerbe
        //Nem tudom esetleg csinálni egy függvényt a civilizationManagerbe ami végig megy az összes civilizationön és kiszedi belőle
        //az összes citizent és egy listaként továbbítja, nem tudom lehet hogy ez faszság
        citizenVisualizer.Init(civilizationController);
    }
}
