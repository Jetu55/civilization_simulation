using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class BuildingManager
{
    private byte civID;
    private GridSystem gridSystem;
    private SpatialEntityRegistry entityRegistry;
    private BuildingRegistry buildingRegistry;

    private List<BuildingEntity> buildings = new List<BuildingEntity>();

    public IReadOnlyList<BuildingEntity> Buildings => buildings.AsReadOnly();

    public BuildingManager(GridSystem gridSystem, SpatialEntityRegistry entityRegistry, byte civID, BuildingRegistry buildingRegistry)
    {
        if (gridSystem == null) throw new ArgumentNullException(nameof(gridSystem));
        if (buildingRegistry == null) throw new ArgumentNullException(nameof(buildingRegistry));
        if (entityRegistry == null) throw new ArgumentNullException(nameof(entityRegistry));

        this.civID = civID;
        this.gridSystem = gridSystem;
        this.entityRegistry = entityRegistry;
        this.buildingRegistry = buildingRegistry;
    }

    public bool CanPlaceBuilding(BuildingDataSO buildingData, Vector2Int startPos)
    {
        for (int x = 0; x < buildingData.Width; x++)
        {
            for (int z = 0; z < buildingData.Height; z++)
            {
                int checkX = startPos.x + x;
                int checkZ = startPos.y + z;

                if (checkX < 0 || checkX >= gridSystem.Width || checkZ < 0 || checkZ >= gridSystem.Height) return false;

                GridNodeData node = gridSystem.GetNode(checkX, checkZ);

                if (node.GridEntity != null || node.Locks > 0) return false;

                if (node.OwnerID != civID) return false;
            }
        }
        return true;
    }

    public bool PlaceBuilding(BuildingService service, Vector2Int startPos)
    {
        if (!buildingRegistry.TryGetBuilding(service, out var buildingData)) return false;
        if (!CanPlaceBuilding(buildingData, startPos)) return false;

        BuildingEntity newBuilding = new BuildingEntity(buildingData, startPos, civID);
        buildings.Add(newBuilding);

        gridSystem.AddEntity(startPos.x, startPos.y, newBuilding);

        return true;
    }

    public void Destroy()
    {
        buildingRegistry.Dispose();
    }
}
