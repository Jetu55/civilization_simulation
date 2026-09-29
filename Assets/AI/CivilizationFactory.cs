using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class CivilizationFactory
{
    readonly List<Civilization> civList;
    readonly List<BuildingDataSO> defaultBuildingsList;
    readonly TerritoryVisualizer territoryVisualizer;
    readonly GridSystem gridSystem;
    readonly GlobalCivilizationEvents globalEvents;
    readonly SpatialEntityRegistry entityRegistry;
    readonly GridEvents gridEvents;
    readonly IPathFinding pathFinding;
    readonly ILogger logger;

    public CivilizationFactory(List<Civilization> civList, List<BuildingDataSO> defaultBuildingsList,
        GlobalCivilizationEvents globalEvents, SpatialEntityRegistry entityRegistry,
        TerritoryVisualizer territoryVisualizer, GridSystem gridSystem, GridEvents gridEvents,
        IPathFinding pathFinding, ILogger logger
        )
    {
        this.civList = civList ?? throw new ArgumentNullException(nameof(civList));
        this.defaultBuildingsList = defaultBuildingsList ?? throw new ArgumentNullException(nameof(defaultBuildingsList));
        this.globalEvents = globalEvents ?? throw new ArgumentNullException(nameof(globalEvents));
        this.entityRegistry = entityRegistry ?? throw new ArgumentNullException(nameof(entityRegistry));
        this.territoryVisualizer = territoryVisualizer == null ? throw new ArgumentNullException(nameof(territoryVisualizer)) : territoryVisualizer;
        this.gridSystem = gridSystem ?? throw new ArgumentNullException(nameof(gridSystem));
        this.gridEvents = gridEvents ?? throw new ArgumentNullException(nameof(gridEvents));
        this.pathFinding = pathFinding ?? throw new ArgumentNullException(nameof(pathFinding));
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public Civilization CreateCivilization(byte id, CitizenRaceSO citizenRaceSO, float initialPopulation, bool startWithMaxResources)
    {
        if (citizenRaceSO == null) throw new ArgumentNullException(nameof(citizenRaceSO));

        ConstructionOrchestrator constructionOrchestrator = new ConstructionOrchestrator();
        CivilizationData data = new CivilizationData(Color.red, id, citizenRaceSO);
        LocalCivilizationEvents localEvents = new LocalCivilizationEvents();

        CitizenResearchBonusProvider citizenResearchBonuses = new CitizenResearchBonusProvider(localEvents);
        CivilizationResearchBonusProvider civResearchBonuses = new CivilizationResearchBonusProvider(localEvents);
        CivilizationBuildingBonusProvider civBuildingBonusProvider = new CivilizationBuildingBonusProvider(localEvents);

        CivilizationCombinedBonus civCombinedBonus = new CivilizationCombinedBonus(localEvents);
        civCombinedBonus.AddBonusProvider(citizenResearchBonuses);
        civCombinedBonus.AddBonusProvider(civResearchBonuses);
        civCombinedBonus.AddBonusProvider(civBuildingBonusProvider);

        RelationManager relationManager = new RelationManager(civList, data, globalEvents, localEvents);
        TaskManager taskManager = new TaskManager();
        ResourceManager resourceManager = new ResourceManager(localEvents, id, startWithMaxResources, civCombinedBonus);

        BuildingContext _buildingContext = new BuildingContext(localEvents, resourceManager, civCombinedBonus);
        BuildingRegistry buildingRegistry = new BuildingRegistry(defaultBuildingsList, localEvents);
        BuildingManager buildingManager = new BuildingManager(buildingRegistry, territoryVisualizer, id, gridSystem, Color.green, localEvents, taskManager, _buildingContext, citizenRaceSO.BuildingVisuals);

        List<CitizenEntity> citizens = new List<CitizenEntity>();

        CivilizationStatManager civStatManager = new CivilizationStatManager(data.RaceSO.BaseNeedsSO, localEvents, citizens, citizenRaceSO);

        CivilizationContext _civContext = new CivilizationContext(Color.yellow, id, citizenRaceSO, gridSystem, entityRegistry, gridEvents, pathFinding, localEvents, taskManager, taskManager, resourceManager, logger, civCombinedBonus, buildingManager.Queries);

        CitizenManager citizenManager = new CitizenManager(_civContext, citizens);
        WorkplaceManager workplaceManager = new WorkplaceManager(localEvents);

        constructionOrchestrator.Init(resourceManager, buildingManager);

        int x = Random.Range(50, 950);
        int y = Random.Range(50, 950);
        Vector2Int startPos = new Vector2Int(x, y);

        if (!buildingManager.ForcePlaceBuilding(BuildingType.MainBuilding, startPos))
        {
            Debug.LogError("Couldnt place MainBuilding");
        }

        ResourceCollectionExecutor resourceCollectionExecutor = new ResourceCollectionExecutor(resourceManager, taskManager, civStatManager, id, entityRegistry, buildingManager, gridSystem);
        WorkplaceAssignerExecutor workplaceAssignerExecutor = new WorkplaceAssignerExecutor(workplaceManager, taskManager);

        CivilizationDirector director = new CivilizationDirector(buildingManager, localEvents, resourceCollectionExecutor, constructionOrchestrator, workplaceAssignerExecutor);

        ResourceMonitor resourceMonitor = new ResourceMonitor(resourceManager, localEvents);
        ResourceStorageMonitor resourceStorageMonitor = new ResourceStorageMonitor(resourceManager, localEvents, civStatManager);
        ExpansionMonitor expansionMonitor = new ExpansionMonitor(civStatManager, buildingManager.Queries, localEvents);
        WorkplaceMonitor workplaceMonitor = new WorkplaceMonitor(workplaceManager, localEvents);
        ResourceGenerationWorkplaceMonitor resourceGenerationWorkplaceMonitor = new ResourceGenerationWorkplaceMonitor(resourceManager, localEvents);
        ResidencyMonitor residencyMonitor = new ResidencyMonitor(localEvents, buildingManager.Queries, civStatManager);

        director.AddMonitor(resourceMonitor);
        director.AddMonitor(resourceStorageMonitor);
        director.AddMonitor(expansionMonitor);
        director.AddMonitor(workplaceMonitor);
        director.AddMonitor(resourceGenerationWorkplaceMonitor);
        director.AddMonitor(residencyMonitor);

        Vector3 citizenStartPos = new Vector3(startPos.x + 0.5f, 0f, startPos.y - 0.5f);

        List<TimedAction> routineActions = new List<TimedAction>();

        // - Routines creation
        CitizenSpawnerRoutine citizenSpawner = new CitizenSpawnerRoutine(citizenRaceSO, civCombinedBonus, localEvents, citizenStartPos, id);
        MaintenanceRoutine maintenanceRoutine = new MaintenanceRoutine(buildingManager.Queries, resourceManager);

        // - Routines assignment
        routineActions.Add(new AutoTimedAction(citizenSpawner.RunRoutine, citizenSpawner.RunFrequency));
        routineActions.Add(new AutoTimedAction(maintenanceRoutine.RunRoutine, maintenanceRoutine.RunFrequency));

        for (int i = 0; i < initialPopulation; i++)
        {
            citizenSpawner.AddCitizen();
        }

        Civilization createdCiv = new Civilization(
            data,
            citizenManager,
            buildingManager,
            resourceManager,
            director,
            workplaceManager,
            relationManager,
            civCombinedBonus,
            civStatManager,
            citizenResearchBonuses,
            civResearchBonuses,
            civBuildingBonusProvider,
            globalEvents,
            routineActions);

        civList.Add(createdCiv);

        globalEvents.InvokeCivilizationCreated(createdCiv);
        return createdCiv;
    }
}