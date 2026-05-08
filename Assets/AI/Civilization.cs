using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Civilization : IDisposable
{
    public CivilizationData Data { get; private set; }
    public CitizenManager Citizens { get; private set; }
    public TaskManager TaskManager { get; private set; }
    public BuildingManager Buildings { get; private set; }
    public ResourceManager ResourceManager { get; private set; }
    public LocalCivilizationEvents LocalEvents { get; private set; }
    public CivilizationDirector Director { get; private set; }
    public WorkplaceManager WorkplaceManager { get; private set; }

    private CivilizationBonuses civBonuses;
    private CivilizationStats civStats;
    private bool startWithMaxResources;

    public Civilization(byte id, CitizenRaceSO citizenRaceSO, GridSystem gridSystem,
        SpatialEntityRegistry entityRegistry, float gridSize, GridEvents gridEvents,
        IPathFinding pathFinding, BuildingRegistry buildingRegistry, TerritoryVisualizer territoryVisualizer, float initialPopulation,
        LocalCivilizationEvents localCivEvents, ILogger logger, CivilizationBaseNeedsSO baseNeedsSO, bool startWithMaxResources)
    {
        // TEST SETTINGS
        this.startWithMaxResources = startWithMaxResources;
        //
        ConstructionOrchestrator constructionOrchestrator = new ConstructionOrchestrator();
        TaskManager = new TaskManager();
        ResourceManager = new ResourceManager(localCivEvents, id, startWithMaxResources);

        civStats = new CivilizationStats(baseNeedsSO, localCivEvents);
        civBonuses = new CivilizationBonuses(localCivEvents);

        //TaskManager.AddCitizenTask(new GatherResourceTask(ResourceGroup.Wood, 0));
        //TESTGatherSequentialResource();
        //TESTGatherSequentialResource();
        //TESTGatherSequentialResource();
        //TESTGatherSequentialResource();
        //TESTGatherSequentialResource();
        //TESTGatherSequentialResource();
        //TESTGatherSequentialResource();
        //TESTGatherSequentialResource();


        CivilizationContext civContext = new CivilizationContext(Color.red, id, citizenRaceSO, gridSystem, entityRegistry, gridEvents, pathFinding, localCivEvents, TaskManager, TaskManager, ResourceManager, logger);
        
        Data = new CivilizationData(Color.red, id, citizenRaceSO);
        Citizens = new CitizenManager(civContext);
        Buildings = new BuildingManager(civContext, buildingRegistry, territoryVisualizer);
        WorkplaceManager = new WorkplaceManager(localCivEvents);

        constructionOrchestrator.Init(ResourceManager, Buildings);

        LocalEvents = localCivEvents;

        Vector2Int startPos = new Vector2Int(80 + (id-1) * 45, 80 + (id-1) * 45);
        //Vector2Int startPos = new Vector2Int(Random.Range(50, gridSystem.Width - 50), Random.Range(50, gridSystem.Height - 50));
        //Buildings.PlaceBuilding(BuildingType.MainBuilding, startPos);
        
        if(!Buildings.ForcePlaceBuilding(BuildingType.MainBuilding, startPos))
        {
            Debug.LogError("Couldnt place MainBuilding");
        }

        SpawnInitialPopulation(startPos, this, initialPopulation);

        //TEST
        constructionOrchestrator.TryConstruct(BuildingType.Farm, out var rask);

        //executors
        ResourceCollectionExecutor resourceCollectionExecutor = new ResourceCollectionExecutor(ResourceManager, TaskManager, civStats, id, entityRegistry, Buildings, gridSystem);
        WorkplaceAssignerExecutor workplaceAssignerExecutor = new WorkplaceAssignerExecutor(WorkplaceManager, TaskManager);
        //executors end

        //monitors
        ResourceMonitor resourceMonitor = new ResourceMonitor(ResourceManager, LocalEvents);
        ResourceStorageMonitor resourceStorageMonitor = new ResourceStorageMonitor(ResourceManager, LocalEvents, civStats);
        ExpansionMonitor expansionMonitor = new ExpansionMonitor(civStats, Buildings, LocalEvents);
        WorkplaceMonitor workplaceMonitor = new WorkplaceMonitor(WorkplaceManager, LocalEvents);
        //monitors end

        Director = new CivilizationDirector(LocalEvents, resourceCollectionExecutor, constructionOrchestrator, workplaceAssignerExecutor);
        Director.AddMonitor(resourceMonitor);
        Director.AddMonitor(resourceStorageMonitor);
        Director.AddMonitor(expansionMonitor);
        Director.AddMonitor(workplaceMonitor);
    }

    public void UpdateCivilization()
    {
        Director.RunMonitors();
        //resourceCollectionService.RunService();
    }

    public void Dispose()
    {
        Buildings.Destroy();
        ResourceManager.Dispose();
        Director.Dispose();
        civBonuses.Dispose();
        //workplaceManager
    }

    private void SpawnInitialPopulation(Vector2Int position, Civilization civilization, float initialPopulation)
    {
        if (civilization.Data == null)
        {
            Debug.LogError("Civilization Data is null");
            return;
        }
        if (civilization.Data.RaceSO == null)
        {
            Debug.LogError("RaceSO is null");
            return;
        }
        for (int i = 0; i < initialPopulation; i++)
        {
            Vector3 spawnPos = new Vector3(position.x + Random.Range(-25f, 25f), 0f, position.y + Random.Range(-25f, 25f));
            CitizenEntity newCitizen = new CitizenEntity(civilization.Data.RaceSO, civBonuses, LocalEvents, spawnPos, 0);
        }
    }

    private void TESTGatherSequentialResource()
    {
        List<ICitizenTask> tasks = new List<ICitizenTask>();
        tasks.Add(new GatherResourceTask(ResourceGroup.Wood, 0));

        SequentialSharedTask seq = new SequentialSharedTask(0, tasks);
        seq.Start(TaskManager);
    }
}
