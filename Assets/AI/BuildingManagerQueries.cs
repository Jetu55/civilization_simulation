using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class BuildingManagerQueries
{
    private readonly List<BuildingEntity> buildings;
    private readonly BuildingRegistry registry;
    private readonly Dictionary<BuildingDataSO, BuildingCounts> buildingsLimits;
    private readonly Dictionary<ICitizenTask, BlueprintEntity> activeConstructions;

    public IReadOnlyList<BuildingEntity> Buildings => buildings.AsReadOnly();

    public BuildingManagerQueries(List<BuildingEntity> buildings,
        BuildingRegistry registry, Dictionary<BuildingDataSO, BuildingCounts> buildingsLimits,
        Dictionary<ICitizenTask, BlueprintEntity> activeConstructions)
    {
        this.buildings = buildings;
        this.registry = registry;
        this.buildingsLimits = buildingsLimits;
        this.activeConstructions = activeConstructions;
    }

    public int BuildingCount => buildings.Count;
    public int ActiveConstructionCount => activeConstructions.Count;

    public bool TryGetBuildingForConstruction(BuildingType type, out BuildingDataSO buildingData)
    {
        foreach (BuildingDataSO buildingDataSO in registry.GetBuildingsByTypeSortedBestScore(type))
        {
            if (buildingsLimits.TryGetValue(buildingDataSO, out BuildingCounts value))
            {
                if (value.CanBuild)
                {
                    buildingData = buildingDataSO;
                    return true;
                }
            }
        }
        buildingData = null;
        return false;
    }

    public bool TryGetBuilding(BuildingType type, out BuildingEntity building)
    {
        foreach (BuildingEntity buildingEntity in buildings)
        {
            if (buildingEntity.TryGetModule(type, out IBuildingModule module))
            {
                building = buildingEntity;
                return true;
            }
        }
        building = null;
        return false;
    }

    public bool TryGetResourceGeneratorBuildingForConstruction(ResourceGroup resGroup, out BuildingDataSO buildingData)
    {
        foreach (BuildingDataSO buildingDataSO in registry.GetResourceGenerationBuildingsBySortedBestScore(resGroup))
        {
            if (buildingsLimits.TryGetValue(buildingDataSO, out BuildingCounts value))
            {
                if (value.CanBuild)
                {
                    buildingData = buildingDataSO;
                    return true;
                }
            }
        }
        buildingData = null;
        return false;
    }

    /// <summary>
    /// Returns the number of buildings that expand the territory, included the currently under construction ones.
    /// Main building is excluded.
    /// </summary>
    /// <returns></returns>
    public int AllTerritoryExpanderCount()
    {
        int count = BuiltTerritoryExpanderCount();

        foreach(BlueprintEntity blueprint in activeConstructions.Values)
        {
            if (blueprint.IsTerritoryExpander) count++;
        }

        return count;
    }

    /// <summary>
    /// Returns the number of buildings that expand the territory, excluded the currently under construction ones.
    /// Main building is excluded.
    /// </summary>
    /// <returns></returns>
    public int BuiltTerritoryExpanderCount()
    {
        int count = 0;
        foreach (BuildingEntity building in buildings)
        {
            if (building.IsTerritoryExpander) count++;
        }
        return count - 1;
    }

    /// <summary>
    /// Returns the current buildings that expands the territory, excluded the currently under construction ones
    /// </summary>
    /// <returns>Territory expanders list</returns>
    public List<BuildingEntity> GetTerritoryExpanders()
    {
        return buildings.Where(b => b.IsTerritoryExpander)
            .ToList();
    }

    public List<BuildingEntity> GetTerritoryExpandersShuffled()
    {
        return buildings.Where(b => b.IsTerritoryExpander)
            .OrderBy(x => Guid.NewGuid())
            .ToList();
    }

    public int CurrentBuildingsCountByType(BuildingType type)
    {
        int count = buildings.Count(b => b.HasModule(type));
        count += activeConstructions.Count(b => b.Value.BuildingData.HasBuildingType(type));
        return count;
    }

    public BuildingEntity GetRandomBuilding(bool skipMainBuilding = false)
    {
        if (buildings.Count == 0) return null;
        int startIndex = skipMainBuilding ? 1 : 0;
        int random = Random.Range(Mathf.Min(startIndex, buildings.Count - 1), buildings.Count);
        if (buildings.Count < 0) Debug.LogError("buildings count < 0");
        if (random < 0) Debug.LogError("random < 0 : random: " + random);
        if (random >= buildings.Count) Debug.LogError("random > bulding count: random: " + random);
        return buildings[random];
    }

    public float AverageBuildingHealthPercent()
    {
        if (buildings.Count == 0)
        {
            return 0f;
        }

        float totalPercent = 0;

        foreach(BuildingEntity building in buildings)
        {
            totalPercent += building.HP.Health.HP / building.HP.Health.MaxHP;
        }

        return totalPercent / buildings.Count * 100;
    }
}
