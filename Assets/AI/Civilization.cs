using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Civilization : IDisposable
{
    public CivilizationData Data { get; private set; }
    public CitizenManager CitizenManager { get; private set; }
    public TaskManager TaskManager { get; private set; }
    public BuildingManager BuildingManager { get; private set; }
    public ResourceManager ResourceManager { get; private set; }
    public LocalCivilizationEvents LocalEvents { get; private set; }
    public CivilizationDirector Director { get; private set; }
    public WorkplaceManager WorkplaceManager { get; private set; }

    CivilizationCombinedBonus civCombinedBonus;
    private CivilizationStatManager civStatManager;
    private CitizenResearchBonusProvider citizenResearchBonuses;
    private CivilizationResearchBonusProvider civResearchBonuses;
    private CivilizationBuildingBonusProvider civBuildingBonusProvider;
    private CitizenSpawnerRoutine citizenSpawner;
    private bool startWithMaxResources;

    readonly List<AutoTimedAction> routineActions = new List<AutoTimedAction>();

    public Civilization(byte id, CitizenRaceSO citizenRaceSO, GridSystem gridSystem,
        SpatialEntityRegistry entityRegistry, float gridSize, GridEvents gridEvents,
        IPathFinding pathFinding, BuildingRegistry buildingRegistry, TerritoryVisualizer territoryVisualizer, float initialPopulation,
        LocalCivilizationEvents localCivEvents, ILogger logger, CivilizationBaseNeedsSO baseNeedsSO, bool startWithMaxResources)
    {
        // TEST SETTINGS
        this.startWithMaxResources = startWithMaxResources;
        //
        ConstructionOrchestrator constructionOrchestrator = new ConstructionOrchestrator();

        //bonus providers
        citizenResearchBonuses = new CitizenResearchBonusProvider(localCivEvents);
        civResearchBonuses = new CivilizationResearchBonusProvider(localCivEvents);
        civBuildingBonusProvider = new CivilizationBuildingBonusProvider(localCivEvents);
        //bonus providers end
        civCombinedBonus = new CivilizationCombinedBonus();
        civCombinedBonus.AddBonusProvider(citizenResearchBonuses);
        civCombinedBonus.AddBonusProvider(civResearchBonuses);
        civCombinedBonus.AddBonusProvider(civBuildingBonusProvider);

        TaskManager = new TaskManager();
        ResourceManager = new ResourceManager(localCivEvents, id, startWithMaxResources, civCombinedBonus);

        BuildingContext _buildingContext = new BuildingContext(localCivEvents, ResourceManager, civCombinedBonus);
        BuildingManager = new BuildingManager(buildingRegistry, territoryVisualizer, id, gridSystem, Color.green, localCivEvents, TaskManager, _buildingContext);

        List<CitizenEntity> citizens = new List<CitizenEntity>();

        civStatManager = new CivilizationStatManager(baseNeedsSO, localCivEvents, citizens, citizenRaceSO);

        CivilizationContext _civContext = new CivilizationContext(Color.yellow, id, citizenRaceSO, gridSystem, entityRegistry, gridEvents, pathFinding, localCivEvents, TaskManager, TaskManager, ResourceManager, logger, civCombinedBonus, BuildingManager.Queries);
        
        Data = new CivilizationData(Color.red, id, citizenRaceSO);
        CitizenManager = new CitizenManager(_civContext, citizens);
        WorkplaceManager = new WorkplaceManager(localCivEvents);

        constructionOrchestrator.Init(ResourceManager, BuildingManager);

        LocalEvents = localCivEvents;

        //TEST START POS
        int x = Random.Range(50, 950);
        int y = Random.Range(50, 950);
        Vector2Int startPos = new Vector2Int(x, y);

        //
        //Vector2Int startPos = new Vector2Int(80 + (id-1) * 45, 80 + (id-1) * 45);

        //Vector2Int startPos = new Vector2Int(Random.Range(50, gridSystem.Width - 50), Random.Range(50, gridSystem.Height - 50));
        //Buildings.PlaceBuilding(BuildingType.MainBuilding, startPos);
        if (!BuildingManager.ForcePlaceBuilding(BuildingType.MainBuilding, startPos))
        {
            Debug.LogError("Couldnt place MainBuilding");
        }

        //TEST
        //constructionOrchestrator.TryConstruct(BuildingType.ResourceGenerator, out var rask);

        //executors
        ResourceCollectionExecutor resourceCollectionExecutor = new ResourceCollectionExecutor(ResourceManager, TaskManager, civStatManager, id, entityRegistry, BuildingManager, gridSystem);
        WorkplaceAssignerExecutor workplaceAssignerExecutor = new WorkplaceAssignerExecutor(WorkplaceManager, TaskManager);
        //executors end

        //monitors
        ResourceMonitor resourceMonitor = new ResourceMonitor(ResourceManager, LocalEvents);
        ResourceStorageMonitor resourceStorageMonitor = new ResourceStorageMonitor(ResourceManager, LocalEvents, civStatManager);
        ExpansionMonitor expansionMonitor = new ExpansionMonitor(civStatManager, BuildingManager.Queries, LocalEvents);
        WorkplaceMonitor workplaceMonitor = new WorkplaceMonitor(WorkplaceManager, LocalEvents);
        ResourceGenerationWorkplaceMonitor resourceGenerationWorkplaceMonitor = new ResourceGenerationWorkplaceMonitor(ResourceManager, LocalEvents);
        ResidencyMonitor residencyMonitor = new ResidencyMonitor(LocalEvents, BuildingManager.Queries, civStatManager);
        //monitors end

        Director = new CivilizationDirector(BuildingManager, LocalEvents, resourceCollectionExecutor, constructionOrchestrator, workplaceAssignerExecutor);
        Director.AddMonitor(resourceMonitor);
        Director.AddMonitor(resourceStorageMonitor);
        Director.AddMonitor(expansionMonitor);
        Director.AddMonitor(workplaceMonitor);
        Director.AddMonitor(resourceGenerationWorkplaceMonitor);
        Director.AddMonitor(residencyMonitor);

        List<IRoutine> routines = new List<IRoutine>();
        Vector3 citizenStartPos = new Vector3(startPos.x+0.5f, 0f, startPos.y-0.5f);
        //Routines
        citizenSpawner = new CitizenSpawnerRoutine(citizenRaceSO, civCombinedBonus, LocalEvents, citizenStartPos, id);

        routines.Add(citizenSpawner);
        routines.Add(new MaintenanceRoutine(BuildingManager.Queries, ResourceManager));
        //Routines end

        SpawnInitialPopulation(this, initialPopulation);

        foreach (IRoutine routine in routines)
        {
            routineActions.Add(new AutoTimedAction(routine.RunRoutine, routine.RunFrequency));
        }
    }

    public void UpdateCivilization()
    {
        Director.RunMonitors();
        for(int i = 0; i < routineActions.Count; i++)
        {
            routineActions[i].Run();
        }
    }

    public void Dispose()
    {
        BuildingManager.Dispose();
        ResourceManager.Dispose();
        Director.Dispose();
        citizenResearchBonuses.Dispose();
        civResearchBonuses.Dispose();
        //workplaceManager
    }

    private void SpawnInitialPopulation(Civilization civilization, float initialPopulation)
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
            citizenSpawner.AddCitizen();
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
