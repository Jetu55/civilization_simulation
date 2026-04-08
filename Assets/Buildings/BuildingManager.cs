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
    private LocalCivilizationEvents LocalEvents;

    private List<BuildingEntity> buildings = new List<BuildingEntity>();
    private TerritoryVisualizer territoryVisualizer;
    private Color civColor;

    private BuildingContext buildingContext;

    public IReadOnlyList<BuildingEntity> Buildings => buildings.AsReadOnly();

    public BuildingManager(GridSystem gridSystem, SpatialEntityRegistry entityRegistry, byte civID, BuildingRegistry buildingRegistry, TerritoryVisualizer territoryVisualizer, Color civColor, LocalCivilizationEvents localCivEvents)
    {
        if (gridSystem == null) throw new ArgumentNullException(nameof(gridSystem));
        if (buildingRegistry == null) throw new ArgumentNullException(nameof(buildingRegistry));
        if (entityRegistry == null) throw new ArgumentNullException(nameof(entityRegistry));
        if (territoryVisualizer == null) throw new ArgumentNullException(nameof(territoryVisualizer));


        this.civID = civID;
        this.gridSystem = gridSystem;
        this.entityRegistry = entityRegistry;
        this.buildingRegistry = buildingRegistry;
        this.territoryVisualizer = territoryVisualizer;
        this.civColor = civColor;
        LocalEvents = localCivEvents;

        buildingContext = new BuildingContext(LocalEvents);

        LocalEvents.BuildingDestroyed += BuildingDestroyed;
    }

    public bool PlaceBuilding(BuildingType service, Vector2Int startPos)
    {
        Debug.LogWarning(service.ToString());
        if (!buildingRegistry.TryGetBuilding(service, out var buildingData)) return false;
        if (!CanPlaceBuilding(buildingData, startPos)) return false;

        BuildingEntity newBuilding = new BuildingEntity(buildingData, startPos, civID, buildingContext);
        buildings.Add(newBuilding);

        gridSystem.AddEntity(startPos.x, startPos.y, newBuilding);
        territoryVisualizer.UpdateTerritory(civID, startPos, buildingData.TerritoryRadius, civColor, newBuilding.Width, newBuilding.Height);

        return true;
    }

    private bool CanPlaceBuilding(BuildingDataSO buildingData, Vector2Int startPos)
    {
        return gridSystem.CanPlaceEntity(buildingData.Width, buildingData.Height, startPos.x, startPos.y, civID, buildingData.IsTerritoryExpander);
    }

    public void Destroy()
    {
        buildingRegistry.Dispose();
        LocalEvents.BuildingDestroyed -= BuildingDestroyed;
    }

    private void BuildingDestroyed(BuildingEntity destroyedBuilding)
    {
        buildings.Remove(destroyedBuilding);
        gridSystem.RemoveEntity(destroyedBuilding);
    }

    public void TestRemoveBuilding()
    {
        if (buildings.Count > 1)
        {
            BuildingEntity buildingToRemove = buildings[buildings.Count-1];
            buildingToRemove.RemoveBuilding();
            territoryVisualizer.UpdateTerritory(civID, buildingToRemove.Position, buildingToRemove.TerritoryRadius, civColor, buildingToRemove.Width, buildingToRemove.Height);
        }
    }
}
