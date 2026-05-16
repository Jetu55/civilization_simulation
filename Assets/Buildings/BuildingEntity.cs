using System.Collections.Generic;
using UnityEngine;

public class BuildingEntity : IGridEntity, ITerritory, ILockGrid
{
    public BuildingDataSO BuildingData { get; private set; }

    private readonly Dictionary<BuildingType, IBuildingModule> modules = new Dictionary<BuildingType, IBuildingModule>();

    private readonly LocalCivilizationEvents localEvents;

    public bool IsWalkable => false;
    public int Width => BuildingData.Width;
    public int Height => BuildingData.Height;
    public int LockRadius => BuildingData.LockRadius;
    public Vector2Int Position { get; private set; }
    public Vector3 InteractPosition { get; private set; }
    public byte OwnerID { get; private set; }
    public IEnumerable<BuildingType> ModuleTypes => modules.Keys;
    public int TerritoryRadius => BuildingData.TerritoryRadius;
    public bool IsTerritoryExpander => BuildingData.IsTerritoryExpander;

    public bool IsValid { get; private set; } = true;
    private BuildingContext buildingContext;

    public BuildingEntity(BuildingDataSO data, Vector2Int position, byte ownerID, BuildingContext buildingContext)
    {
        localEvents = buildingContext.LocalEvents;
        BuildingData = data;
        Position = position;
        InteractPosition = new Vector3(position.x + 0.5f, 0, position.y-0.5f);
        OwnerID = ownerID;

        this.buildingContext = buildingContext;

        foreach (BuildingServiceDataSO serviceData in data.Services)
        {
            IBuildingModule module = serviceData.CreateModule(buildingContext);

            modules[module.BuildingType] = module;
        }
    }

    public bool TryGetModule<T>(BuildingType type, out T module) where T : class, IBuildingModule
    {
        if (modules.TryGetValue(type, out IBuildingModule value))
        {
            module = value as T;
            return true;
        }
        module = null;
        return false;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="type">Which building type ypu are searching for</param>
    /// <param name="priority">The modules workplace current priority</param>
    /// <returns>true if there is a type you are searcing for and the priority value, false if the module was not found then priority is -1</returns>
    public bool TryGetModuleWorkplacePriority(BuildingType type, out int priority)
    {
        if(modules.TryGetValue(type, out IBuildingModule module))
        {
            priority = module.GetCurrentWorkplacePriority(buildingContext);
            return true;
        }
        priority = -1;
        return false;
    }

    public void Execute(CitizenEntity citizen)
    {
        foreach (IBuildingModule module in modules.Values)
        {
            module.Execute(citizen);
        }
    }

    public void RemoveBuilding()
    {
        foreach(IBuildingModule module in modules.Values)
        {
            module.OnDestroy();
        }
        localEvents.InvokeBuildingDestroyed(this);
        IsValid = false;
        buildingContext = null;
    }

    public override string ToString()
    {
        string desc = $"Building: {BuildingData.BuildingName}, OwnerID: {OwnerID} Modules: ";
        foreach (IBuildingModule module in modules.Values)
        {
            desc += $" {module.ToString()}";
        }
        return desc;
    }
}
