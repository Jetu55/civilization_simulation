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
    private ITaskSubmitter taskSubmitter;

    public IReadOnlyList<BuildingEntity> Buildings => buildings.AsReadOnly();

    public BuildingManager(CivilizationContext civilizationContext, BuildingRegistry buildingRegistry, TerritoryVisualizer territoryVisualizer)
    {
        if (civilizationContext == null) throw new ArgumentNullException(nameof(civilizationContext));
        if (buildingRegistry == null) throw new ArgumentNullException(nameof(buildingRegistry));
        if (territoryVisualizer == null) throw new ArgumentNullException(nameof(territoryVisualizer));


        civID = civilizationContext.ID;
        gridSystem = civilizationContext.GridSystem;
        entityRegistry = civilizationContext.SpatialEntityRegistry;
        this.buildingRegistry = buildingRegistry;
        this.territoryVisualizer = territoryVisualizer;
        civColor = civilizationContext.Color;
        LocalEvents = civilizationContext.LocalCivilizationEvents;
        taskSubmitter = civilizationContext.TaskSubmitter;

        buildingContext = new BuildingContext(LocalEvents, civilizationContext.ResourceManager);

        LocalEvents.BuildingDestroyed += BuildingDestroyed;
        LocalEvents.BlueprintCreated += OnBlueprintCompleted;
    }

    public bool ForcePlaceBuilding(BuildingType service, Vector2Int startPos)
    {
        if (!buildingRegistry.TryGetBuilding(service, out var buildingData)) return false;
        gridSystem.ForceRemoveEntitiesInArea(startPos.x, startPos.y, buildingData.Width, buildingData.Height);

        FinalizeBuilding(buildingData, startPos);

        return true;
    }

    public bool PlaceBuilding(BuildingType service, Vector2Int startPos)
    {
        //Van-e a kért szolgáltatást biztosító épület
        if (!buildingRegistry.TryGetBuilding(service, out var buildingData)) return false;
        //Letehető-e az épület a kért helyre
        if (!CanPlaceBuilding(buildingData, startPos)) return false;

        //Blueprint létrehozása és elhelyezése a térképen
        BlueprintEntity blueprintEntity = new BlueprintEntity(buildingData, startPos, LocalEvents.InvokeBlueprintCreated);
        gridSystem.AddBlueprint(startPos.x, startPos.y, blueprintEntity);

        //A blokkoló resourcok megkersése
        List<ResourceEntity> blockingResources = gridSystem.GetResourcesInArea(startPos.x, startPos.y, buildingData.Width, buildingData.Height);
        
        //Taskok a resourcok kiszedésére
        List<ICitizenTask> tasks = new List<ICitizenTask>();

        foreach (ResourceEntity blockingResource in blockingResources)
        {
            //Debug.LogError($"rrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrr");
            tasks.Add(new GatherResourceTask(ResourceGroup.Wood, 1, blockingResource));
        }

        //Task az épület megépítésére
        tasks.Add(new ConstructTask(1, blueprintEntity));

        SequentialCitizenTask constructionQueue = new SequentialCitizenTask(1, tasks);
        constructionQueue.Start(taskSubmitter);

        return true;
    }

    private void FinalizeBuilding(BuildingDataSO buildingData, Vector2Int startPos)
    {
        //Debug.Log($"FinalizeBuilding: {buildingData.name} at {startPos}");
        BuildingEntity newBuilding = new BuildingEntity(buildingData, startPos, civID, buildingContext);
        buildings.Add(newBuilding);

        gridSystem.AddEntity(startPos.x, startPos.y, newBuilding);
        territoryVisualizer.UpdateTerritory(civID, startPos, buildingData.TerritoryRadius, civColor, newBuilding.Width, newBuilding.Height);
    }

    private bool CanPlaceBuilding(BuildingDataSO buildingData, Vector2Int startPos)
    {
        return gridSystem.CanPlaceEntity(startPos.x, startPos.y, buildingData.Width, buildingData.Height, buildingData.LockRadius, civID);
    }

    public void Destroy()
    {
        buildingRegistry.Dispose();
        LocalEvents.BuildingDestroyed -= BuildingDestroyed;
        LocalEvents.BlueprintCreated -= OnBlueprintCompleted;
    }

    private void BuildingDestroyed(BuildingEntity destroyedBuilding)
    {
        buildings.Remove(destroyedBuilding);
        gridSystem.RemoveEntity(destroyedBuilding);
    }

    private void OnBlueprintCompleted(BlueprintEntity blueprintEntity)
    {
        gridSystem.RemoveBlueprint(blueprintEntity);
        FinalizeBuilding(blueprintEntity.buildingDataSO, blueprintEntity.Position);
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
