using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BuildingManager : IDisposable
{
    private byte civID;
    private readonly GridSystem gridSystem;
    private readonly BuildingRegistry buildingRegistry;
    private readonly LocalCivilizationEvents LocalEvents;

    private readonly List<BuildingEntity> buildings = new List<BuildingEntity>();
    private readonly TerritoryVisualizer territoryVisualizer;
    private readonly Color civColor;

    private readonly BuildingContext buildingContext;
    private readonly ITaskSubmitter taskSubmitter;

    public IReadOnlyList<BuildingEntity> Buildings => buildings.AsReadOnly();
    private readonly Dictionary<BuildingDataSO, BuildingCounts> buildingsLimits = new Dictionary<BuildingDataSO, BuildingCounts>();
    private readonly Dictionary<ICitizenTask, BlueprintEntity> activeConstructions = new Dictionary<ICitizenTask, BlueprintEntity>();

    const int TERRITORY_EXPANDER_EXTRA_RANGE = 10;

    //TODO readonlyvá tenni
    private struct BuildingCounts
    {
        public int Count;
        public int Pending;
        public int Max;

        public readonly bool CanBuild => Max > Count + Pending;
    }

    public BuildingManager(CivilizationContext civilizationContext, BuildingRegistry buildingRegistry, TerritoryVisualizer territoryVisualizer)
    {
        if (civilizationContext == null) throw new ArgumentNullException(nameof(civilizationContext));
        if (buildingRegistry == null) throw new ArgumentNullException(nameof(buildingRegistry));
        if (territoryVisualizer == null) throw new ArgumentNullException(nameof(territoryVisualizer));


        civID = civilizationContext.ID;
        gridSystem = civilizationContext.GridSystem;
        this.buildingRegistry = buildingRegistry;
        this.territoryVisualizer = territoryVisualizer;
        civColor = civilizationContext.Color;
        LocalEvents = civilizationContext.LocalCivilizationEvents;
        taskSubmitter = civilizationContext.TaskSubmitter;

        buildingContext = new BuildingContext(LocalEvents, civilizationContext.ResourceManager, civilizationContext.CombinedBonus);

        LocalEvents.BuildingDestroyed += BuildingDestroyed;
        LocalEvents.BlueprintCreated += OnBlueprintCompleted;
        LocalEvents.Research.NumberOfMaxBuildingsChanged += BuildingLimitChanged;

        buildingRegistry.InitWithBuildingManager();
    }

    public bool TryGetBuildingForConstruction(BuildingType type, out BuildingDataSO buildingData)
    {
        foreach (BuildingDataSO buildingDataSO in buildingRegistry.GetBuildingsByTypeSortedBestScore(type))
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
        foreach (BuildingDataSO buildingDataSO in buildingRegistry.GetResourceGenerationBuildingsBySortedBestScore(resGroup))
        {
            if(buildingsLimits.TryGetValue(buildingDataSO, out BuildingCounts value))
            {
                if(value.CanBuild)
                {
                    buildingData = buildingDataSO;
                    return true;
                }
            }
        }
        buildingData = null;
        return false;
    }

    public bool ForcePlaceBuilding(BuildingType service, Vector2Int startPos)
    {
        if (!TryGetBuildingForConstruction(service, out BuildingDataSO buildingData)) return false;
        if (!CanPlaceBuilding(buildingData, startPos)) return false;

        if (!buildingsLimits.TryGetValue(buildingData, out BuildingCounts current))
        {
            Debug.LogError("Olyan épületet akar kiszedni a buildingsLimitből ami nincs is...");
            return false;
        }

        if (!current.CanBuild) return false;

        gridSystem.ForceRemoveEntitiesInArea(startPos.x, startPos.y, buildingData.Width, buildingData.Height);
        UpdateBuildingLimits(buildingData, 0, 0, 1);

        FinalizeBuilding(buildingData, startPos);

        return true;
    }

    private void UpdateBuildingLimits(BuildingDataSO buildingData, int MaxChange, int CountChange, int PendingChange)
    {
        BuildingCounts current = buildingsLimits[buildingData];
        buildingsLimits[buildingData] = new BuildingCounts { Count = current.Count + CountChange, Max = current.Max + MaxChange, Pending = current.Pending + PendingChange };
        Debug.Log($"Building Limits: {buildingData.BuildingName} - Max: {buildingsLimits[buildingData].Max} - Current: {buildingsLimits[buildingData].Count} - Pending: {buildingsLimits[buildingData].Pending}");
    }

    public bool PlaceBuilding(BuildingDataSO buildingData, Vector2Int startPos, out ICitizenTask task)
    {
        task = null;
        //Letehető-e az épület a kért helyre
        if (!CanPlaceBuilding(buildingData, startPos)) return false;

        //Nem értük-e el a limitet ennél az épület típusnál
        if (!buildingsLimits.TryGetValue(buildingData, out BuildingCounts current))
        {
            Debug.LogError("Olyan épületet akar kiszedni a buildingsLimitből ami nincs is...");
            return false;
        }
        if (!current.CanBuild) return false;

        //Blueprint létrehozása és elhelyezése a térképen
        BlueprintEntity blueprintEntity = new BlueprintEntity(buildingData, startPos, LocalEvents.InvokeBlueprintCreated);
        gridSystem.AddBlueprint(startPos.x, startPos.y, blueprintEntity);

        //A blokkoló resourcok megkersése
        List<ResourceEntity> blockingResources = gridSystem.GetResourcesInArea(startPos.x, startPos.y, buildingData.Width, buildingData.Height);

        //Taskok a resourcok kiszedésére
        List<ICitizenTask> constructionTasks = new List<ICitizenTask>();

        foreach (ResourceEntity blockingResource in blockingResources)
        {
            //Debug.LogError($"rrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrr");
            constructionTasks.Add(new GatherResourceTask(ResourceGroup.Wood, 1, blockingResource));
        }

        //Task az épület megépítésére
        constructionTasks.Add(new ConstructTask(1, blueprintEntity));

        SequentialSharedTask constructionQueue = new SequentialSharedTask(1, constructionTasks);

        FinalizeConstructionTask(constructionQueue, blueprintEntity);

        UpdateBuildingLimits(buildingData, 0, 0, 1);
        task = constructionQueue;
        return true;
    }

    public bool TryGetPlace(BuildingDataSO building, out Vector2Int pos)
    {
        foreach (BuildingEntity expander in buildings.Where(b => b.IsTerritoryExpander))
        {
            int extraRange = building.IsTerritoryExpander ? TERRITORY_EXPANDER_EXTRA_RANGE : 0;
            int minX = Mathf.Max(expander.Position.x - expander.TerritoryRadius - extraRange, 0);
            int minZ = Mathf.Max(expander.Position.y - expander.TerritoryRadius - extraRange, 0);

            int offsetWidth = expander.TerritoryRadius + expander.Width - building.Width + extraRange;
            int offsetHeight = expander.TerritoryRadius + expander.Height - building.Height + extraRange;

            int maxX = Mathf.Min(expander.Position.x + offsetWidth, gridSystem.Width);
            int maxZ = Mathf.Min(expander.Position.y + offsetHeight, gridSystem.Height);

            for (int x = minX; x < maxX; x++)
            {
                for (int z = minZ; z < maxZ; z++)
                {
                    if (CanPlaceBuilding(building, x, z))
                    {
                        pos = new Vector2Int(x, z);
                        return true;
                    }
                }
            }
        }

        pos = new Vector2Int(-10,-10);
        return false;
    }

    private void OnConstructionTaskEnded(ICitizenTask task, TaskResult result)
    {
        task.OnTaskEnded -= OnConstructionTaskEnded;

        if (activeConstructions.TryGetValue(task, out BlueprintEntity blueprint))
        {
            if (result != TaskResult.Success)
            {
                Debug.LogError("Ez nem error, csak jelzés, hogy volt olyan épület aminek Failed lett a ConstructionQueue-ja");
                UpdateBuildingLimits(blueprint.buildingDataSO, 0, 0, -1);
                gridSystem.RemoveBlueprint(blueprint);
            }
            activeConstructions.Remove(task);
            LocalEvents.InvokeBlueprintDestroyed(blueprint);
        }
    }

    private void FinalizeConstructionTask(ICitizenTask task, BlueprintEntity blueprint)
    {
        task.OnTaskEnded += OnConstructionTaskEnded;
        task.Start(taskSubmitter);
        activeConstructions[task] = blueprint;
        LocalEvents.InvokeBlueprintPlaced(blueprint);
    }

    private void BuildingLimitChanged(BuildingDataSO buildingData, int amount)
    {
        if(buildingsLimits.TryGetValue(buildingData, out BuildingCounts value))
        {
            UpdateBuildingLimits(buildingData, amount, 0, 0);
        }
        else
        {
            buildingsLimits[buildingData] = new BuildingCounts { Count = 0, Pending = 0, Max = amount };
            Debug.Log($"Building Limits: {buildingData.BuildingName} - Max: {buildingsLimits[buildingData].Max} - Current: {buildingsLimits[buildingData].Count} - Pending: {buildingsLimits[buildingData].Pending}");
        }
    }

    private void FinalizeBuilding(BuildingDataSO buildingData, Vector2Int startPos)
    {
        //Debug.Log($"FinalizeBuilding: {buildingData.name} at {startPos}");
        BuildingEntity newBuilding = new BuildingEntity(buildingData, startPos, civID, buildingContext);
        buildings.Add(newBuilding);

        gridSystem.AddEntity(startPos.x, startPos.y, newBuilding);
        territoryVisualizer.UpdateTerritory(civID, startPos, buildingData.TerritoryRadius, civColor, newBuilding.Width, newBuilding.Height);

        UpdateBuildingLimits(buildingData, 0, 1, -1);
        LocalEvents.InvokeBuildingCreated(newBuilding);
    }

    private bool CanPlaceBuilding(BuildingDataSO buildingData, Vector2Int startPos)
    {
        return CanPlaceBuilding(buildingData, startPos.x, startPos.y);
    }

    private bool CanPlaceBuilding(BuildingDataSO buildingData, int x, int z)
    {
        return gridSystem.CanPlaceEntity(x, z, buildingData.Width, buildingData.Height, buildingData.LockRadius, civID);
    }

    public void Dispose()
    {
        buildingRegistry.Dispose();
        LocalEvents.BuildingDestroyed -= BuildingDestroyed;
        LocalEvents.BlueprintCreated -= OnBlueprintCompleted;
        LocalEvents.Research.NumberOfMaxBuildingsChanged -= BuildingLimitChanged;
    }

    private void BuildingDestroyed(BuildingEntity destroyedBuilding)
    {
        buildings.Remove(destroyedBuilding);
        gridSystem.RemoveEntity(destroyedBuilding);
        UpdateBuildingLimits(destroyedBuilding.BuildingData, 0, -1, 0);
    }

    private void OnBlueprintCompleted(BlueprintEntity blueprintEntity)
    {
        gridSystem.RemoveBlueprint(blueprintEntity);
        FinalizeBuilding(blueprintEntity.buildingDataSO, blueprintEntity.Position);
    }

    /// <summary>
    /// Returns the number of buildings that expand the territory, included the currently under construction ones
    /// </summary>
    /// <returns></returns>
    public int CurrentTerritoryExpanders()
    {
        //Megépített összes épület ami növeli a territoryt
        int count = buildings.Where(b => b.IsTerritoryExpander).Count();
        //A jelenleg építés alatt lévő terület növelők
        count += activeConstructions.Where(kvp => kvp.Value.IsTerritoryExpander).Count();
        //kivonjuk a főépületet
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
