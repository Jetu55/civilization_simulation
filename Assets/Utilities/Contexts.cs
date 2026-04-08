public class CitizenTaskContext
{
    public GridSystem GridSystem { get; private set; }
    public SpatialEntityRegistry SpatialEntityRegistry { get; private set; }
    public IPathFinding PathFinding { get; private set; }
    public byte CivID { get; private set; }
    public int MaxSearchIterations { get; set; }
    public CitizenTaskContext(GridSystem gridSystem, SpatialEntityRegistry spatialEntityRegistry, IPathFinding pathFinding, byte civID, int maxSearchIterations)
    {
        GridSystem = gridSystem;
        SpatialEntityRegistry = spatialEntityRegistry;
        PathFinding = pathFinding;
        CivID = civID;
        MaxSearchIterations = maxSearchIterations;
    }
}
