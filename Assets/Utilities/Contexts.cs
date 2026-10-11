using UnityEngine;

public class CitizenTaskContext
{
    public GridSystem GridSystem { get; private set; }
    public SpatialEntityRegistry SpatialEntityRegistry { get; private set; }
    public IPathFinding PathFinding { get; private set; }
    public byte CivID { get; private set; }
    public int MaxSearchIterations { get; set; }
    public ITaskSubmitter TaskSubmitter { get; private set; }
    public TaskQueries TaskQueries { get; private set; }
    public MilitaryManager MilitaryManager { get; private set; }
    public BuildingManagerQueries BuildingQueries { get; private set; }
    public CitizenTaskContext(GridSystem gridSystem, SpatialEntityRegistry spatialEntityRegistry,
        IPathFinding pathFinding, byte civID, int maxSearchIterations, ITaskSubmitter taskSubmitter,
        TaskQueries taskQueries, MilitaryManager militaryManager, BuildingManagerQueries buildingQueries)
    {
        GridSystem = gridSystem;
        SpatialEntityRegistry = spatialEntityRegistry;
        PathFinding = pathFinding;
        CivID = civID;
        MaxSearchIterations = maxSearchIterations;
        TaskSubmitter = taskSubmitter;
        TaskQueries = taskQueries;
        MilitaryManager = militaryManager;
        BuildingQueries = buildingQueries;
    }
}

public class CivilizationContext
{
    public Color Color { get; private set; }
    public byte ID { get; private set; }
    public CitizenRaceSO RaceSO { get; private set; }
    public GridSystem GridSystem { get; private set; }
    public SpatialEntityRegistry SpatialEntityRegistry { get; private set; }
    public GridEvents GridEvents { get; private set; }
    public IPathFinding PathFinding { get; private set; }
    public LocalCivilizationEvents LocalCivilizationEvents { get; private set;}
    public ITaskSubmitter TaskSubmitter { get; private set; }
    public ITaskProvider TaskProvider { get; private set; }
    public IResourceManager ResourceManager { get; private set; }
    public ILogger Logger { get; private set; }
    public CivilizationCombinedBonus CombinedBonus { get; private set; }
    public BuildingManagerQueries BuildingManagerQueries { get; private set; }

    public CivilizationContext(Color color, byte id, CitizenRaceSO raceSO, GridSystem gridSystem,
        SpatialEntityRegistry spatialEntityRegistry, GridEvents gridEvents, IPathFinding pathFinding,
        LocalCivilizationEvents localCivilizationEvents, ITaskSubmitter taskSubmitter,
        ITaskProvider taskProvider, IResourceManager resourceManager, ILogger logger,
        CivilizationCombinedBonus combinedBonus, BuildingManagerQueries buildingManagerQueries)
    {
        Color = color;
        ID = id;
        RaceSO = raceSO;
        GridSystem = gridSystem;
        SpatialEntityRegistry = spatialEntityRegistry;
        GridEvents = gridEvents;
        PathFinding = pathFinding;
        LocalCivilizationEvents = localCivilizationEvents;
        TaskSubmitter = taskSubmitter;
        TaskProvider = taskProvider;
        ResourceManager = resourceManager;
        Logger = logger;
        CombinedBonus = combinedBonus;
        BuildingManagerQueries = buildingManagerQueries;
    }
}

public class BuildingContext
{
    public LocalCivilizationEvents LocalEvents { get; private set; }
    public IResourceManager ResourceManager { get; private set; }
    public CivilizationCombinedBonus CombinedBonus { get; private set; }

    public BuildingContext(LocalCivilizationEvents localEvents, IResourceManager resourceManager, CivilizationCombinedBonus combinedBonus)
    {
        ResourceManager = resourceManager;
        LocalEvents = localEvents;
        CombinedBonus = combinedBonus;
    }
}
