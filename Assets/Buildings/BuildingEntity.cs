using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingEntity : IGridEntity
{
    public BuildingDataSO BuildingData { get; private set; }
    public bool IsWalkable => false;
    public int Width => BuildingData.Width;
    public int Height => BuildingData.Height;
    public int LockRadius => BuildingData.LockRadius;
    public Vector2Int Position { get; private set; }
    public byte OwnerID { get; private set; }

    public BuildingEntity(BuildingDataSO data, Vector2Int position, byte ownerID)
    {
        BuildingData = data;
        Position = position;
        OwnerID = ownerID;
    }
}
