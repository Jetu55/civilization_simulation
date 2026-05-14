using System;
using System.Collections.Generic;
using UnityEngine;
public class ConstructionOrchestrator
{
    private ResourceManager resourceManager;
    private BuildingManager buildingManager;

    private bool initialized = false;

    private Dictionary<ICitizenTask, BuildingDataSO> activeConstructions = new Dictionary<ICitizenTask, BuildingDataSO>();

    public void Init(ResourceManager resourceManager, BuildingManager buildingManager)
    {
        if (resourceManager == null) throw new NullReferenceException(nameof(resourceManager));
        if (buildingManager == null) throw new NullReferenceException(nameof(buildingManager));

        this.buildingManager = buildingManager;
        this.resourceManager = resourceManager;

        initialized = true;
    }

    public bool TryConstruct(BuildingType type, out ICitizenTask task)
    {
        if (!initialized) throw new Exception("BuildingService wasn't initialized!");

        if (!buildingManager.TryGetBuildingForConstruction(type, out BuildingDataSO building))
        {
            task = null;
            return false;
        }

        if (!resourceManager.HaveEnoughResourceFor(building))
        {
            task = null;
            return false;
        }

        if (!buildingManager.TryGetPlace(building, out Vector2Int position))
        {
            task = null;
            return false;
        }

        if (!buildingManager.PlaceBuilding(building, position, out task))
        {
            task = null;
            return false;
        }

        resourceManager.RemoveResources(building.ResourceCosts);
        activeConstructions[task] = building;
        task.OnTaskEnded += HandleOnTaskEnded;
        return true;
    }

    public bool TryConstruct(BuildingType type, ResourceGroup resGroup, out ICitizenTask task)
    {
        if (!initialized) throw new Exception("BuildingService wasn't initialized!");

        if (!buildingManager.TryGetBuildingForConstruction(type, out BuildingDataSO building))
        {
            task = null;
            return false;
        }

        if (!resourceManager.HaveEnoughResourceFor(building))
        {
            task = null;
            return false;
        }

        if (!buildingManager.TryGetPlace(building, out Vector2Int position))
        {
            task = null;
            return false;
        }

        if (!buildingManager.PlaceBuilding(building, position, out task))
        {
            task = null;
            return false;
        }

        resourceManager.RemoveResources(building.ResourceCosts);
        activeConstructions[task] = building;
        task.OnTaskEnded += HandleOnTaskEnded;
        return true;
    }

    public bool TryConstruct(BuildingDataSO building, out ICitizenTask task)
    {
        if (!initialized) throw new Exception("BuildingService wasn't initialized!");

        if (!resourceManager.HaveEnoughResourceFor(building))
        {
            task = null;
            return false;
        }

        if (!buildingManager.TryGetPlace(building, out Vector2Int position))
        {
            task = null;
            return false;
        }

        if (!buildingManager.PlaceBuilding(building, position, out task))
        {
            task = null;
            return false;
        }

        resourceManager.RemoveResources(building.ResourceCosts);
        activeConstructions[task] = building;
        task.OnTaskEnded += HandleOnTaskEnded;
        return true;
    }

    private void HandleOnTaskEnded(ICitizenTask task, TaskResult result)
    {
        task.OnTaskEnded -= HandleOnTaskEnded;

        if (activeConstructions.TryGetValue(task, out BuildingDataSO building))
        {
            if (result == TaskResult.Failure)
            {
                resourceManager.AddResources(building.ResourceCosts);
            }
            activeConstructions.Remove(task);
        }
        else
        {
            Debug.LogError("Ilyen nem lehet. activeConstructionben nincs benne a task ami végetért");
        }
    }
}
