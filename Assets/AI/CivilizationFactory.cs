using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class CivilizationFactory
{
    readonly Civilization[] civIds;
    readonly List<Civilization> civs;
    readonly List<BuildingDataSO> defaultBuildingsList;
    readonly GridSystem gridSystem;
    readonly GlobalCivilizationEvents globalEvents;
    readonly SpatialEntityRegistry entityRegistry;
    readonly GridEvents gridEvents;
    readonly IPathFinding pathFinding;
    readonly ILogger logger;
    readonly BountyBoardService bountyBoardService;
    readonly ICivilizationIdentifier civilizationIdentifier;
    readonly GameEvents gameEvents;

    readonly TaskQueries taskQueries;
    readonly BuildingDataSO mainBuildingSO;

    private const int MAX_RESOURCE_SEARCH_ITERATIONS = 2;

    delegate bool PlacementMethod(BuildingManager buildingManager, out Vector2Int pos);

    public CivilizationFactory(Civilization[] civIds, List<Civilization> civs, List<BuildingDataSO> defaultBuildingsList,
        GlobalCivilizationEvents globalEvents, SpatialEntityRegistry entityRegistry,
        GridSystem gridSystem, GridEvents gridEvents,
        IPathFinding pathFinding, ILogger logger, BountyBoardService bountyBoardService,
        ICivilizationIdentifier civilizationIdentifier, GameEvents gameEvents
        )
    {
        this.civIds = civIds ?? throw new ArgumentNullException(nameof(civIds));
        this.civs = civs ?? throw new ArgumentNullException(nameof(civs));
        this.defaultBuildingsList = defaultBuildingsList ?? throw new ArgumentNullException(nameof(defaultBuildingsList));
        this.globalEvents = globalEvents ?? throw new ArgumentNullException(nameof(globalEvents));
        this.entityRegistry = entityRegistry ?? throw new ArgumentNullException(nameof(entityRegistry));
        this.gridSystem = gridSystem ?? throw new ArgumentNullException(nameof(gridSystem));
        this.gridEvents = gridEvents ?? throw new ArgumentNullException(nameof(gridEvents));
        this.pathFinding = pathFinding ?? throw new ArgumentNullException(nameof(pathFinding));
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        this.bountyBoardService = bountyBoardService ?? throw new ArgumentNullException(nameof(bountyBoardService));
        this.civilizationIdentifier = civilizationIdentifier ?? throw new ArgumentNullException(nameof(civilizationIdentifier));
        this.gameEvents = gameEvents;

        this.taskQueries = new TaskQueries();

        foreach(BuildingDataSO buildingData in defaultBuildingsList)
        {
            if(buildingData.HasBuildingType(BuildingType.MainBuilding))
            {
                mainBuildingSO = buildingData;
            }
        }

        if(mainBuildingSO == null) throw new ArgumentNullException("[CivilizationFactory] These is no MainBuilding in default buildings");
    }

    public bool TryCreateCivilization(byte id, CitizenRaceSO citizenRaceSO, float initialPopulation, bool startWithMaxResources, out Civilization civ)
    {
        if (!TryCreateCivilization(id, citizenRaceSO, initialPopulation, startWithMaxResources, RandomizedPosition, out civ))
        {
            civ = null;
            return false;
        }

        return true;
    }

    public bool TryCreateCivilization(byte id, CitizenRaceSO citizenRaceSO, float initialPopulation, bool startWithMaxResources, Vector2Int pos, out Civilization civ)
    {
        if (!gridSystem.CanPlaceEntity(pos.x, pos.y, mainBuildingSO.Width, mainBuildingSO.Height, mainBuildingSO.LockRadius, id, mainBuildingSO.IsTerritoryExpander))
        {
            civ = null;
            return false;
        }
        if (!TryCreateCivilization(id, citizenRaceSO, initialPopulation, startWithMaxResources, (BuildingManager buildingManager, out Vector2Int position) => FixPosition(pos, buildingManager, out position), out civ))
        {
            civ = null;
            return false;
        }

        return true;
    }

    bool TryCreateCivilization(byte id, CitizenRaceSO citizenRaceSO, float initialPopulation, bool startWithMaxResources, PlacementMethod placementMethod, out Civilization civ)
    {
        if (citizenRaceSO == null) throw new ArgumentNullException(nameof(citizenRaceSO));

        ConstructionOrchestrator constructionOrchestrator = new ConstructionOrchestrator();
        CivilizationData data = new CivilizationData(ColorGenerator.GetColor(), id, citizenRaceSO);
        LocalCivilizationEvents localEvents = new LocalCivilizationEvents();

        CitizenResearchBonusProvider citizenResearchBonuses = new CitizenResearchBonusProvider(localEvents);
        CivilizationResearchBonusProvider civResearchBonuses = new CivilizationResearchBonusProvider(localEvents);
        CivilizationBuildingBonusProvider civBuildingBonusProvider = new CivilizationBuildingBonusProvider(localEvents);

        CivilizationCombinedBonus civCombinedBonus = new CivilizationCombinedBonus(localEvents);
        civCombinedBonus.AddBonusProvider(citizenResearchBonuses);
        civCombinedBonus.AddBonusProvider(civResearchBonuses);
        civCombinedBonus.AddBonusProvider(civBuildingBonusProvider);

        MilitaryManager militaryManager = new MilitaryManager(localEvents, civilizationIdentifier, globalEvents);
        TaskManager taskManager = new TaskManager();
        ResourceManager resourceManager = new ResourceManager(localEvents, id, startWithMaxResources, civCombinedBonus);

        BuildingContext _buildingContext = new BuildingContext(localEvents, resourceManager, civCombinedBonus);
        BuildingRegistry buildingRegistry = new BuildingRegistry(defaultBuildingsList, localEvents);
        BuildingManager buildingManager = new BuildingManager(buildingRegistry, id, gridSystem, data.CivColor, localEvents, taskManager, _buildingContext, citizenRaceSO.BuildingVisuals, gameEvents);

        if(!placementMethod.Invoke(buildingManager, out Vector2Int startPos))
        {
            Debug.LogWarning("[CivilizationFactory] Could not place main building, civilization creation was aborted");
            civ = null;
            return false;
        }

        ////TEST CIV SPAWN
        //Vector2Int startPos = Vector2Int.zero;
        //bool success = false;
        //for (int i = 0; i < 10; i++)
        //{
        //    int x = Random.Range(50, 950);
        //    int y = Random.Range(50, 950);
        //    startPos = new Vector2Int(x, y);

        //    if (buildingManager.ForcePlaceBuilding(BuildingType.MainBuilding, startPos))
        //    {
        //        success = true;
        //        break;
        //    }
        //}

        //if (!success)
        //{
        //    Debug.LogError("Couldnt place MainBuilding in multiple tries. Civ was not created");
        //    civ = null;
        //    return false;
        //}

        ////TEST CIV SPAWN END

        CivilizationHistory civHistory = new CivilizationHistory();
        RelationManager relationManager = new RelationManager(civs, data, globalEvents, localEvents, civilizationIdentifier);
        BountyManager bountyManager = new (bountyBoardService);
        BountyBidHandler bountyBidHandler = new (id, resourceManager, relationManager);

        List<CitizenEntity> citizens = new List<CitizenEntity>();

        CivilizationStatManager civStatManager = new CivilizationStatManager(data.RaceSO.BaseNeedsSO, localEvents, citizens, citizenRaceSO);

        CivilizationContext _civContext = new CivilizationContext(Color.yellow, id, citizenRaceSO, gridSystem, entityRegistry, gridEvents, pathFinding, localEvents, taskManager, taskManager, resourceManager, logger, civCombinedBonus, buildingManager.Queries);
        CitizenTaskContext _citizenTaskContext = new CitizenTaskContext(gridSystem, entityRegistry, pathFinding, id, MAX_RESOURCE_SEARCH_ITERATIONS, taskManager, taskQueries, militaryManager, buildingManager.Queries);

        CitizenManager citizenManager = new CitizenManager(_civContext, citizens, _citizenTaskContext);
        WorkplaceManager workplaceManager = new WorkplaceManager(localEvents);

        constructionOrchestrator.Init(resourceManager, buildingManager);

        ResourceCollectionExecutor resourceCollectionExecutor = new ResourceCollectionExecutor(resourceManager, taskManager, civStatManager, id, entityRegistry, buildingManager, gridSystem);
        WorkplaceAssignerExecutor workplaceAssignerExecutor = new WorkplaceAssignerExecutor(workplaceManager, taskManager);
        BountyBidExecutor bountyBidExecutor = new (bountyBidHandler, bountyManager);
        ResourceTraderExecutor resourceTradeExecutor = new (id, resourceManager, bountyManager, civHistory);
        CombatantAssignerExecutor combatantAssignerExecutor = new (militaryManager, civStatManager, taskManager);

        CivilizationDirector director = new CivilizationDirector(buildingManager, localEvents, resourceCollectionExecutor,
            constructionOrchestrator, workplaceAssignerExecutor, bountyBidExecutor, resourceTradeExecutor, combatantAssignerExecutor);

        ResourceMonitor resourceMonitor = new ResourceMonitor(resourceManager, localEvents);
        ResourceStorageMonitor resourceStorageMonitor = new ResourceStorageMonitor(resourceManager, localEvents, civStatManager);
        ExpansionMonitor expansionMonitor = new ExpansionMonitor(civStatManager, buildingManager.Queries, localEvents);
        WorkplaceMonitor workplaceMonitor = new WorkplaceMonitor(workplaceManager, localEvents);
        ResourceGenerationWorkplaceMonitor resourceGenerationWorkplaceMonitor = new ResourceGenerationWorkplaceMonitor(resourceManager, localEvents);
        ResidencyMonitor residencyMonitor = new ResidencyMonitor(localEvents, buildingManager.Queries, civStatManager);
        BountyMonitor bountyMonitor = new BountyMonitor(bountyManager, localEvents);
        CombatantAssignerMonitor combatantAssignerMonitor = new CombatantAssignerMonitor(militaryManager, civStatManager, localEvents);

        director.AddMonitor(resourceMonitor);
        director.AddMonitor(resourceStorageMonitor);
        director.AddMonitor(expansionMonitor);
        director.AddMonitor(workplaceMonitor);
        director.AddMonitor(resourceGenerationWorkplaceMonitor);
        director.AddMonitor(residencyMonitor);
        director.AddMonitor(bountyMonitor);
        director.AddMonitor(combatantAssignerMonitor);

        Vector3 citizenStartPos = new Vector3(startPos.x + 0.5f, 0f, startPos.y - 0.5f);

        List<TimedAction> routineActions = new List<TimedAction>();

        // - Routines creation
        CitizenSpawnerRoutine citizenSpawner = new CitizenSpawnerRoutine(citizenRaceSO, civCombinedBonus, localEvents, citizenStartPos, id);
        MaintenanceRoutine maintenanceRoutine = new MaintenanceRoutine(buildingManager.Queries, resourceManager);
        ConflictRelationRoutine conflictRelationRoutine = new ConflictRelationRoutine(militaryManager, relationManager);
        StartConflictRoutine startConflictRoutine = new StartConflictRoutine(relationManager, militaryManager, civilizationIdentifier, id);

        // - Routines assignment
        routineActions.Add(new AutoTimedAction(citizenSpawner.RunRoutine, citizenSpawner.RunFrequency));
        routineActions.Add(new AutoTimedAction(maintenanceRoutine.RunRoutine, maintenanceRoutine.RunFrequency));
        routineActions.Add(new AutoTimedAction(conflictRelationRoutine.RunRoutine, conflictRelationRoutine.RunFrequency));
        routineActions.Add(new AutoTimedAction(startConflictRoutine.RunRoutine, startConflictRoutine.RunFrequency));

        for (int i = 0; i < initialPopulation; i++)
        {
            citizenSpawner.AddCitizen();
        }

        civ = new Civilization(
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
            routineActions,
            militaryManager,
            localEvents
            );

        civIds[id] = civ;
        civs.Add(civ);

        globalEvents.InvokeCivilizationCreated(id);
        return true;
    }

    bool RandomizedPosition(BuildingManager buildingManager, out Vector2Int pos)
    {
        //TEST CIV SPAWN
        pos = Vector2Int.zero;
        bool success = false;
        for (int i = 0; i < 10; i++)
        {
            int x = Random.Range(50, 950);
            int y = Random.Range(50, 950);
            pos = new Vector2Int(x, y);

            if (buildingManager.ForcePlaceBuilding(BuildingType.MainBuilding, pos))
            {
                success = true;
                break;
            }
        }


        return success;

        //TEST CIV SPAWN END
    }

    bool FixPosition(Vector2Int inPos, BuildingManager buildingManager, out Vector2Int pos)
    {
        pos = inPos;
        if (buildingManager.ForcePlaceBuilding(BuildingType.MainBuilding, pos))
        {
            return true;
        }

        return false;
    }
}