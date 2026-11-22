public struct GridNodeData
{
    public int GridEntityID;
    public byte BiomeIndex;
    public byte OwnerID;
    private byte walkableFlagAndLocks; //How many entites are currently locking this grid, if = 0 this grid is buildable, and whether this grid is walkable or not
    public byte TerritoryInfluence;

    public bool IsWalkable
    {
        readonly get => (walkableFlagAndLocks & 128) != 0;
        set
        {
            if (value) walkableFlagAndLocks = (byte)(walkableFlagAndLocks | 128);
            else walkableFlagAndLocks = (byte)(walkableFlagAndLocks & ~128);
        }
    }


    public byte Locks
    {
        readonly get 
        {
            return (byte)(walkableFlagAndLocks & ~128);
        }
        set
        {
            if (value <= 127)
            {
                bool walkableFlag = (walkableFlagAndLocks & 128) != 0;
                walkableFlagAndLocks = (byte)(value);
                walkableFlagAndLocks = walkableFlag ? (byte)(walkableFlagAndLocks | 128) : (byte)(walkableFlagAndLocks & ~128);
            }
        }
    }
}
