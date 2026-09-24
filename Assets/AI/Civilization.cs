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
    public RelationManager RelationManager { get; private set; }

    readonly CivilizationCombinedBonus civCombinedBonus;
    readonly CivilizationStatManager civStatManager;
    readonly CitizenResearchBonusProvider citizenResearchBonuses;
    readonly CivilizationResearchBonusProvider civResearchBonuses;
    readonly CivilizationBuildingBonusProvider civBuildingBonusProvider;
    readonly CitizenSpawnerRoutine citizenSpawner;
    readonly GlobalCivilizationEvents globalEvents;
    readonly bool startWithMaxResources;

    readonly List<TimedAction> routineActions = new List<TimedAction>();

    public Civilization(byte id, CitizenRaceSO citizenRaceSO, GridSystem gridSystem, float gridSize, GridEvents gridEvents,
        IPathFinding pathFinding, float initialPopulation,
        ILogger logger, CivilizationBaseNeedsSO baseNeedsSO, bool startWithMaxResources,
        CivilizationFactory factory)
    {
        // TEST SETTINGS
        this.startWithMaxResources = startWithMaxResources;
        //
        ConstructionOrchestrator constructionOrchestrator = new ConstructionOrchestrator();
        Data = new CivilizationData(Color.red, id, citizenRaceSO);
        LocalEvents = new LocalCivilizationEvents();

        #region Civilization Bonuses

        #region Bonus Prodivers

        citizenResearchBonuses = new CitizenResearchBonusProvider(LocalEvents);
        civResearchBonuses = new CivilizationResearchBonusProvider(LocalEvents);
        civBuildingBonusProvider = new CivilizationBuildingBonusProvider(LocalEvents);

        #endregion

        civCombinedBonus = new CivilizationCombinedBonus(LocalEvents);
        civCombinedBonus.AddBonusProvider(citizenResearchBonuses);
        civCombinedBonus.AddBonusProvider(civResearchBonuses);
        civCombinedBonus.AddBonusProvider(civBuildingBonusProvider);

        #endregion

        RelationManager = factory.CreateRelationManager(Data, LocalEvents);
        TaskManager = new TaskManager();
        ResourceManager = new ResourceManager(LocalEvents, id, startWithMaxResources, civCombinedBonus);

        BuildingContext _buildingContext = new BuildingContext(LocalEvents, ResourceManager, civCombinedBonus);
        BuildingManager = factory.CreateBuildingManager(id, Color.green, LocalEvents, TaskManager, _buildingContext, citizenRaceSO.BuildingVisuals);

        List<CitizenEntity> citizens = new List<CitizenEntity>();

        civStatManager = new CivilizationStatManager(baseNeedsSO, LocalEvents, citizens, citizenRaceSO);

        CivilizationContext _civContext = new CivilizationContext(Color.yellow, id, citizenRaceSO, gridSystem, factory.EntityRegistry, gridEvents, pathFinding, LocalEvents, TaskManager, TaskManager, ResourceManager, logger, civCombinedBonus, BuildingManager.Queries);
        
        CitizenManager = new CitizenManager(_civContext, citizens);
        WorkplaceManager = new WorkplaceManager(LocalEvents);

        constructionOrchestrator.Init(ResourceManager, BuildingManager);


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

        #region Director Setup

        #region Executors
        ResourceCollectionExecutor resourceCollectionExecutor = new ResourceCollectionExecutor(ResourceManager, TaskManager, civStatManager, id, factory.EntityRegistry, BuildingManager, gridSystem);
        WorkplaceAssignerExecutor workplaceAssignerExecutor = new WorkplaceAssignerExecutor(WorkplaceManager, TaskManager);
        #endregion

        Director = new CivilizationDirector(BuildingManager, LocalEvents, resourceCollectionExecutor, constructionOrchestrator, workplaceAssignerExecutor);

        #region Monitors

        // - Monitors creation
        ResourceMonitor resourceMonitor = new ResourceMonitor(ResourceManager, LocalEvents);
        ResourceStorageMonitor resourceStorageMonitor = new ResourceStorageMonitor(ResourceManager, LocalEvents, civStatManager);
        ExpansionMonitor expansionMonitor = new ExpansionMonitor(civStatManager, BuildingManager.Queries, LocalEvents);
        WorkplaceMonitor workplaceMonitor = new WorkplaceMonitor(WorkplaceManager, LocalEvents);
        ResourceGenerationWorkplaceMonitor resourceGenerationWorkplaceMonitor = new ResourceGenerationWorkplaceMonitor(ResourceManager, LocalEvents);
        ResidencyMonitor residencyMonitor = new ResidencyMonitor(LocalEvents, BuildingManager.Queries, civStatManager);

        // - Monitors assignment
        Director.AddMonitor(resourceMonitor);
        Director.AddMonitor(resourceStorageMonitor);
        Director.AddMonitor(expansionMonitor);
        Director.AddMonitor(workplaceMonitor);
        Director.AddMonitor(resourceGenerationWorkplaceMonitor);
        Director.AddMonitor(residencyMonitor);

        #endregion
        #endregion

        Vector3 citizenStartPos = new Vector3(startPos.x+0.5f, 0f, startPos.y-0.5f);

        #region Routines
        List<IRoutine> routines = new List<IRoutine>();

        // - Routines creation
        citizenSpawner = new CitizenSpawnerRoutine(citizenRaceSO, civCombinedBonus, LocalEvents, citizenStartPos, id);

        routines.Add(citizenSpawner);
        routines.Add(new MaintenanceRoutine(BuildingManager.Queries, ResourceManager));

        // - Routines assignment
        foreach (IRoutine routine in routines)
        {
            routineActions.Add(new AutoTimedAction(routine.RunRoutine, routine.RunFrequency));
        }
        #endregion

        SpawnInitialPopulation(this, initialPopulation);

        //TODO Ezt majd a globális kezeléshez kell adni nem helyileg
        globalEvents = factory.GlobalEvents;
        globalEvents.InvokeCivilizationCreated(this);
    }

    public void UpdateCivilization()
    {
        Director.RunMonitors();
        civStatManager.UpdateStats();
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
        civBuildingBonusProvider.Dispose();
        civCombinedBonus.Dispose();
        WorkplaceManager.Dispose();
        RelationManager.Dispose();

        //TODO Ezt majd a globális kezeléshez kell adni nem helyileg
        globalEvents.InvokeCivilizationDisposed(this);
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
