using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class BuildingManager : IDisposable
{
    private byte civID;
    private readonly GridSystem gridSystem;
    private readonly BuildingRegistry buildingRegistry;
    private readonly LocalCivilizationEvents localEvents;

    private readonly List<BuildingEntity> buildings = new List<BuildingEntity>();
    private readonly TerritoryVisualizer territoryVisualizer;
    private readonly Color civColor;

    private readonly BuildingContext buildingContext;
    private readonly ITaskSubmitter taskSubmitter;

    private readonly BuildingVisualThemeSO buildingVisualThemeSO;

    public IReadOnlyList<BuildingEntity> Buildings => buildings.AsReadOnly();
    private readonly Dictionary<BuildingDataSO, BuildingCounts> buildingsLimits = new Dictionary<BuildingDataSO, BuildingCounts>();
    private readonly Dictionary<ICitizenTask, BlueprintEntity> activeConstructions = new Dictionary<ICitizenTask, BlueprintEntity>();

    public BuildingManagerQueries Queries { get; }
    private readonly BuildingManagerConstruction construction;
    readonly GameEvents gameEvents;

    const int TERRITORY_EXPANDER_EXTRA_RANGE = 10;

    public BuildingManager(BuildingRegistry buildingRegistry, TerritoryVisualizer territoryVisualizer,
        byte civId, GridSystem gridSystem, Color civColor, LocalCivilizationEvents localEvents,
        ITaskSubmitter taskSubmitter, BuildingContext buildingContext, BuildingVisualThemeSO buildingVisualThemeSO,
        GameEvents gameEvents
        )
    {
        civID = civId;
        this.gridSystem = gridSystem ?? throw new ArgumentNullException(nameof(gridSystem));
        this.buildingRegistry = buildingRegistry ?? throw new ArgumentNullException(nameof(buildingRegistry));
        this.territoryVisualizer = territoryVisualizer ? territoryVisualizer : throw new ArgumentNullException(nameof(territoryVisualizer));
        this.civColor = civColor;
        this.localEvents = localEvents;
        this.taskSubmitter = taskSubmitter;

        this.buildingContext = buildingContext;
        this.buildingVisualThemeSO = buildingVisualThemeSO;

        this.gameEvents = gameEvents;

        this.localEvents.BuildingDestroyed += BuildingDestroyed;
        this.localEvents.BlueprintCreated += OnBlueprintCompleted;
        this.localEvents.Research.NumberOfMaxBuildingsChanged += BuildingLimitChanged;

        buildingRegistry.InitWithBuildingManager();

        Queries = new BuildingManagerQueries(buildings, buildingRegistry, buildingsLimits, activeConstructions);
        construction = new BuildingManagerConstruction(buildingsLimits, gridSystem);
    }

    public bool ForcePlaceBuilding(BuildingType service, Vector2Int startPos)
    {
        if (!Queries.TryGetBuildingForConstruction(service, out BuildingDataSO buildingData)) return false;
        if (!construction.CanPlaceBuilding(buildingData, startPos, civID)) return false;

        gridSystem.ForceRemoveEntitiesInArea(startPos.x, startPos.y, buildingData.Width, buildingData.Height);
        
        UpdateBuildingLimits(buildingData, 0, 0, 1);

        FinalizeBuilding(buildingData, startPos);

        return true;
    }

    public bool PlaceBuilding(BuildingDataSO buildingData, Vector2Int startPos, out ICitizenTask task)
    {
        task = null;

        if (!construction.CanPlaceBuilding(buildingData, startPos, civID)) return false;

        //Blueprint létrehozása és elhelyezése a térképen
        BlueprintEntity blueprintEntity = new BlueprintEntity(buildingData, buildingVisualThemeSO.GetPrefab(buildingData), startPos, localEvents.InvokeBlueprintCreated);
        gridSystem.PlaceEntity(startPos.x, startPos.y, blueprintEntity);

        //A blokkoló resourcok megkeresése
        List<ResourceEntity> blockingResources = gridSystem.GetResourcesInArea(startPos.x, startPos.y, buildingData.Width, buildingData.Height);

        //Taskok a resourcok kiszedésére
        List<ICitizenTask> constructionTasks = new List<ICitizenTask>();

        foreach (ResourceEntity blockingResource in blockingResources)
        {
            //Debug.LogError($"rrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrrr");
            constructionTasks.Add(new GatherResourceTask(ResourceGroup.Wood, Priorities.ConstrPrior, blockingResource));
        }

        //Task az épület megépítésére
        constructionTasks.Add(new ConstructTask(1, blueprintEntity));

        SequentialSharedTask constructionQueue = new SequentialSharedTask(Priorities.ConstrPrior, constructionTasks);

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

            for(int i = 0; i < 5; i++)
            {
                int x = Random.Range(minX, maxX);
                int z = Random.Range(minZ, maxZ);
                if (construction.CanPlaceBuildingOnGrid(building, x, z, civID))
                {
                    pos = new Vector2Int(x, z);
                    return true;
                }
            }

            for (int x = minX; x < maxX; x++)
            {
                for (int z = minZ; z < maxZ; z++)
                {
                    if (construction.CanPlaceBuildingOnGrid(building, x, z, civID))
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
                UpdateBuildingLimits(blueprint.BuildingData, 0, 0, -1);
                gridSystem.RemovePlacedEntity(blueprint);
            }
            activeConstructions.Remove(task);
            localEvents.InvokeBlueprintDestroyed(blueprint);
        }
    }

    private void UpdateBuildingLimits(BuildingDataSO buildingData, int MaxChange, int CountChange, int PendingChange)
    {
        BuildingCounts current = buildingsLimits[buildingData];
        buildingsLimits[buildingData] = 
            new BuildingCounts(
                current.Count + CountChange,
                current.Pending + PendingChange,
                current.Max + MaxChange
                );
        Debug.Log($"Building Limits: {buildingData.BuildingName} - Max: {buildingsLimits[buildingData].Max} - Current: {buildingsLimits[buildingData].Count} - Pending: {buildingsLimits[buildingData].Pending}");
    }

    private void FinalizeConstructionTask(ICitizenTask task, BlueprintEntity blueprint)
    {
        task.OnTaskEnded += OnConstructionTaskEnded;
        task.Start(taskSubmitter);
        activeConstructions[task] = blueprint;
        localEvents.InvokeBlueprintPlaced(blueprint);
    }

    private void BuildingLimitChanged(BuildingDataSO buildingData, int amount)
    {
        if(buildingsLimits.TryGetValue(buildingData, out BuildingCounts value))
        {
            UpdateBuildingLimits(buildingData, amount, 0, 0);
        }
        else
        {
            buildingsLimits[buildingData] = new BuildingCounts(0, 0, amount);
            Debug.Log($"Building Limits: {buildingData.BuildingName} - Max: {buildingsLimits[buildingData].Max} - Current: {buildingsLimits[buildingData].Count} - Pending: {buildingsLimits[buildingData].Pending}");
        }
    }

    private void FinalizeBuilding(BuildingDataSO buildingData, Vector2Int startPos)
    {
        BuildingEntity newBuilding = new BuildingEntity(buildingData, buildingVisualThemeSO.GetPrefab(buildingData), startPos, civID, buildingContext);
        buildings.Add(newBuilding);

        gridSystem.PlaceEntity(startPos.x, startPos.y, newBuilding);
        //territoryVisualizer.UpdateTerritory(civID, startPos, buildingData.TerritoryRadius, civColor, newBuilding.Width, newBuilding.Height);

        UpdateBuildingLimits(buildingData, 0, 1, -1);
        localEvents.InvokeBuildingCreated(newBuilding);
        if(newBuilding.IsTerritoryExpander) gameEvents.InvokeTerritoryChanged(newBuilding, civColor, civID);
    }

    public void Dispose()
    {
        buildingRegistry.Dispose();
        localEvents.BuildingDestroyed -= BuildingDestroyed;
        localEvents.BlueprintCreated -= OnBlueprintCompleted;
        localEvents.Research.NumberOfMaxBuildingsChanged -= BuildingLimitChanged;
        foreach(BuildingEntity building in buildings)
        {
            gridSystem.RemovePlacedEntity(building);
            if (building.IsTerritoryExpander) gameEvents.InvokeTerritoryChanged(building, civColor, civID);
        }
        buildings.Clear();

        foreach(BlueprintEntity blueprint in activeConstructions.Values)
        {
            gridSystem.RemovePlacedEntity(blueprint);
        }
        activeConstructions.Clear();
    }

    private void BuildingDestroyed(BuildingEntity destroyedBuilding)
    {
        buildings.Remove(destroyedBuilding);
        gridSystem.RemovePlacedEntity(destroyedBuilding);
        UpdateBuildingLimits(destroyedBuilding.BuildingData, 0, -1, 0);
        if (destroyedBuilding.IsTerritoryExpander) gameEvents.InvokeTerritoryChanged(destroyedBuilding, civColor, civID);
    }

    private void OnBlueprintCompleted(BlueprintEntity blueprintEntity)
    {
        gridSystem.RemovePlacedEntity(blueprintEntity);
        FinalizeBuilding(blueprintEntity.BuildingData, blueprintEntity.Position);
    }

    public void TestRemoveBuilding()
    {
        if (buildings.Count > 1)
        {
            BuildingEntity buildingToRemove = buildings[buildings.Count-1];
            buildingToRemove.RemoveBuilding();
            //territoryVisualizer.UpdateTerritory(civID, buildingToRemove.Position, buildingToRemove.TerritoryRadius, civColor, buildingToRemove.Width, buildingToRemove.Height);
        }
    }
}

public readonly struct BuildingCounts
{
    public readonly int Count;
    public readonly int Pending;
    public readonly int Max;

    public BuildingCounts(int Count, int Pending, int Max)
    {
        this.Count = Count;
        this.Pending = Pending;
        this.Max = Max;
    }

    public readonly bool CanBuild => Max > Count + Pending;
}