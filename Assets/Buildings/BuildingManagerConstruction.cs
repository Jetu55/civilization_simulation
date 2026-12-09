using System.Collections.Generic;
using UnityEngine;

public class BuildingManagerConstruction
{
    private readonly Dictionary<BuildingDataSO, BuildingCounts> buildingsLimits;
    private readonly GridSystem gridSystem;

    public BuildingManagerConstruction(Dictionary<BuildingDataSO, BuildingCounts> buildingsLimits, GridSystem gridSystem)
    {
        this.buildingsLimits = buildingsLimits;
        this.gridSystem = gridSystem;
    }

    public bool CanPlaceBuilding(BuildingDataSO buildingData, Vector2Int startPos, byte civId)
    {
        if (!CanPlaceBuildingOnGrid(buildingData, startPos, civId)) return false;

        if (!buildingsLimits.TryGetValue(buildingData, out BuildingCounts current))
        {
            Debug.LogError("Olyan épületet akar kiszedni a buildingsLimitből ami nincs is...");
            return false;
        }

        if (!current.CanBuild) return false;

        return true;
    }

    public bool CanPlaceBuildingOnGrid(BuildingDataSO buildingData, Vector2Int startPos, byte civId)
    {
        return CanPlaceBuildingOnGrid(buildingData, startPos.x, startPos.y, civId);
    }

    public bool CanPlaceBuildingOnGrid(BuildingDataSO buildingData, int x, int z, byte civId)
    {
        return gridSystem.CanPlaceEntity(x, z, buildingData.Width, buildingData.Height, buildingData.LockRadius, civId, buildingData.IsTerritoryExpander);
    }
}
