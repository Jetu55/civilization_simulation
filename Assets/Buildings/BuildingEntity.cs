using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;

public class BuildingEntity : IGridEntity
{
    public BuildingDataSO BuildingData { get; private set; }

    private readonly Dictionary<Type, IBuildingModule> modules = new Dictionary<Type, IBuildingModule>();

    public bool IsWalkable => false;
    public int Width => BuildingData.Width;
    public int Height => BuildingData.Height;
    public int LockRadius => BuildingData.LockRadius;
    public Vector2Int Position { get; private set; }
    public byte OwnerID { get; private set; }
    public IEnumerable<Type> ModuleTypes => modules.Keys;

    public BuildingEntity(BuildingDataSO data, Vector2Int position, byte ownerID)
    {
        BuildingData = data;
        Position = position;
        OwnerID = ownerID;

        foreach (BuildingServiceDataSO serviceData in data.Services)
        {
            IBuildingModule module = serviceData.CreateModule();

            Debug.Log(module.ModuleType);
            modules[module.ModuleType] = module;
        }
    }

    public bool TryGetModule<T>(out T module) where T : class, IBuildingModule
    {
        if(modules.TryGetValue(typeof(T), out IBuildingModule value))
        {
            module = value as T;
            return true;
        }
        module = null;
        return false;
    }

    public void Execute(CitizenEntity citizen)
    {
        foreach (IBuildingModule module in modules.Values)
        {
            module.Execute(citizen);
        }
    }
}
