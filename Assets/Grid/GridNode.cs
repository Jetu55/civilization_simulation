public class GridNode
{
    public int X { get; private set; } //X coordinate (left, right)
    public int Z { get; private set; } //Z coordinate (forward, backward)

    public BiomeDataSO BiomeData { get; private set; }//this grids biomes data

    public IGridEntity GridEntity { get; private set; } //the entity (resource or building) that is on this grid, null if empty

    public bool IsWalkable { get; private set; } = true;

    public GridNode(int x, int z, BiomeDataSO biomeData, IGridEntity gridEntity = null)
    {
        X = x;
        Z = z;
        BiomeData = biomeData;
        GridEntity = gridEntity;
    }

    public void ChangeBiomeData(BiomeDataSO biomeData)
    {
        BiomeData = biomeData;
    }

    public void PlaceEntity(IGridEntity entity)
    {
        GridEntity = entity;
        IsWalkable = entity.IsWalkable;
    }

    public void RemoveEntity()
    {
        GridEntity = null;
        IsWalkable = true;
    }

    override public string ToString()
    {
        return $"X: {X}, Z: {Z}, Biome Name: {BiomeData.BiomeName}, Entity: {GridEntity?.ToString() ?? "Empty"}";
    }
}
