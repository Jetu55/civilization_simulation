using System.Collections.Generic;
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
    [Inject] GameUIController gameUIController;

    [Header("References")]
    [SerializeField] GameSettings gameSettings;
    [SerializeField] Transform civParentHolder;
    [SerializeField] DayNightCycle dayNightCycle;
    [SerializeField] List<BiomeDataSO> biomeList;
    [SerializeField] List<CitizenRaceSO> citizenRaceList;

    GridEvents gridEvents = new GridEvents();
    GameEvents gameEvents = new GameEvents();

    void OnApplicationQuit()
    {
        Debug.Log(PerformanceLogger.GetRuntimeInfoLog());
    }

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
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;

        InitCitizenSO();
        SpatialEntityRegistry registry = new SpatialEntityRegistry(gridEvents);

        gameUIController.Init();

        worldController.Init(biomeList);
        playerController.Init(worldController, gameSettings.ControlsSettings);
        dayNightCycle.Init(gameSettings.VisualSettings, gameEvents);

        IPathFinding pathFinding = new GreedyPathFinding(worldController.GridSystem);

        buildingVisualizer.Init(worldController.GridSize);
        civilizationManager.Init(worldController.GridSystem, worldController.GridSize, registry, pathFinding, civParentHolder, citizenRaceList);
    }

    void InitCitizenSO()
    {
        foreach(CitizenRaceSO citizenRaceSO in citizenRaceList) citizenRaceSO.Init(biomeList);
    }
}
