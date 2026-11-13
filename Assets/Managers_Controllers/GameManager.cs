using System.Collections.Generic;
using UnityEngine;

public class GameManager : ValidatedMonoBehaviour, IDIInitializer
{
    [Header("Controller References")]
    [Inject] WorldController worldController;
    [Inject] PlayerController playerController;
    [Inject] CivilizationManager civilizationManager;
    //[Inject] CitizenVisualizer citizenVisualizer;
    [Inject] BuildingVisualizer buildingVisualizer;
    [Inject] GameUIController gameUIController;
    [Inject] FullTerritoryVisualizer fullTerritoryVisualizer;
    [Inject] BorderTerritoryVisualizer borderTerritoryVisualizer;

    [Header("References")]
    [SerializeField] GameSettings gameSettings;
    [SerializeField] Transform civParentHolder;
    [SerializeField] DayNightCycle dayNightCycle;
    [SerializeField] List<BiomeDataSO> biomeList;
    [SerializeField] List<CitizenRaceSO> citizenRaceList;
    [SerializeField] Transform selectionHighlightPrefab;

    GridEvents gridEvents = new GridEvents();
    GameEvents gameEvents = new GameEvents();
    UIEvents uiEvents = new UIEvents();
    ILogger logger = new Logger();

    void OnApplicationQuit()
    {
        Debug.Log(PerformanceLogger.GetRuntimeInfoLog());
    }

    public object[] InitializeDI()
    {
        return new object[]
        {
            uiEvents,
            gridEvents,
            gameEvents,
            logger
        };
    }

    protected override void Awake_()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;

        Transform selectionHighlight = Instantiate(selectionHighlightPrefab);

        InitCitizenSO();
        SpatialEntityRegistry registry = new SpatialEntityRegistry(gridEvents);

        BiomeResourceCatalog biomeResourceCatalog = new BiomeResourceCatalog(biomeList);
        
        worldController.Init(biomeList);
        GridSystem gridSystem = worldController.GridSystem;

        borderTerritoryVisualizer.Init(gridSystem.Width, gridSystem.Height, gridSystem);
        fullTerritoryVisualizer.Init(gridSystem.Width, gridSystem.Height, gridSystem);

        new UITerritoryEventsHandler(uiEvents, borderTerritoryVisualizer, fullTerritoryVisualizer);

        gameUIController.Init(biomeResourceCatalog, citizenRaceList);

        PlayerToolManager playerToolManager = new PlayerToolManager(uiEvents, civilizationManager, selectionHighlight, biomeResourceCatalog, civilizationManager);
        PlayerGridInteraction playerGridInteraction = new PlayerGridInteraction(gridSystem, gridEvents, logger, playerToolManager.DefaultTool, uiEvents);
        new UIPlayerToolEventsHandler(uiEvents, playerToolManager, playerGridInteraction);

        playerController.Init(worldController, gameSettings.ControlsSettings, playerGridInteraction);
        dayNightCycle.Init(gameSettings.VisualSettings, gameEvents);

        IPathFinding pathFinding = new GreedyPathFinding(gridSystem);

        buildingVisualizer.Init();
        civilizationManager.Init(worldController.GridSystem, registry, pathFinding, civParentHolder, citizenRaceList);
    }

    void InitCitizenSO()
    {
        foreach(CitizenRaceSO citizenRaceSO in citizenRaceList) citizenRaceSO.Init(biomeList);
    }
}
