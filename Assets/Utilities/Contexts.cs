using UnityEngine;

public class CitizenTaskContext
{
    public GridSystem GridSystem { get; private set; }
    public SpatialEntityRegistry SpatialEntityRegistry { get; private set; }
    public IPathFinding PathFinding { get; private set; }
    public byte CivID { get; private set; }
    public int MaxSearchIterations { get; set; }
    public ITaskSubmitter TaskSubmitter { get; private set; }
    public CitizenTaskContext(GridSystem gridSystem, SpatialEntityRegistry spatialEntityRegistry, IPathFinding pathFinding, byte civID, int maxSearchIterations, ITaskSubmitter taskSubmitter)
    {
        GridSystem = gridSystem;
        SpatialEntityRegistry = spatialEntityRegistry;
        PathFinding = pathFinding;
        CivID = civID;
        MaxSearchIterations = maxSearchIterations;
        TaskSubmitter = taskSubmitter;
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
    public BuildingService BuildingService { get; private set; }

    public CivilizationContext(Color color, byte id, CitizenRaceSO raceSO, GridSystem gridSystem, SpatialEntityRegistry spatialEntityRegistry, GridEvents gridEvents, IPathFinding pathFinding, LocalCivilizationEvents localCivilizationEvents, ITaskSubmitter taskSubmitter, ITaskProvider taskProvider, IResourceManager resourceManager, BuildingService buildingService)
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
        BuildingService = buildingService;
    }
}

public class BuildingContext
{
    public LocalCivilizationEvents LocalEvents { get; private set; }
    public IResourceManager ResourceManager { get; private set; }

    public BuildingContext(LocalCivilizationEvents localEvents, IResourceManager resourceManager)
    {
        ResourceManager = resourceManager;
        LocalEvents = localEvents;
    }
}
