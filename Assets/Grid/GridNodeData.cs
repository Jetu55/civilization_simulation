public struct GridNodeData
{
    public byte BiomeIndex;
    public byte OwnerID;
    public bool IsWalkable;
    public byte Locks; //How many entites are currendly locking this grid, if = 0 this grid is buildable
    public int GridEntityID;
    //public IGridEntity GridEntity;
}
