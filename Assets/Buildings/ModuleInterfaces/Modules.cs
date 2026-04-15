using System.Linq;
using UnityEngine;

public class StorageModule : IStorageModule
{
    public BuildingType BuildingType => BuildingType.Storage;
    private LocalCivilizationEvents localCivEvents;
    private IResourceManager resourceManager;
    private float maxStorage;

    public StorageModule(float MaxCapacity, BuildingContext buildingContext)
    {
        localCivEvents = buildingContext.LocalEvents;
        resourceManager = buildingContext.ResourceManager;
        foreach (ResourceGroup group in System.Enum.GetValues(typeof(ResourceGroup)))
        {
            localCivEvents.InvokeResourceStorageChanged(group, MaxCapacity);
        }
        maxStorage = MaxCapacity;
    }

    // Returns the amount that was added to the storage
    public float AddResource(ResourceGroup group, float amount)
    {
        float resourceAdded = resourceManager.AddResource(group, amount);
        return resourceAdded;
    }

    public float RemoveResource(ResourceGroup group, float requestedAmount)
    {
        float removedAmount = resourceManager.RemoveResource(group, requestedAmount);
        return removedAmount;
    }

    public void Execute(CitizenEntity citizen)
    {
        var citizenResources = citizen.StoredResources.ToList();

        foreach (var kvp in citizenResources)
        {
            ResourceGroup group = kvp.Key;
            float amount = kvp.Value;

            float addedAmount = AddResource(group, amount);
            citizen.RemoveResource(group, addedAmount);
        }
    }

    public override string ToString()
    {
        return $"StorageModule: {maxStorage} Storage space ";
    }

    public void OnDestroy()
    {
        foreach (ResourceGroup group in System.Enum.GetValues(typeof(ResourceGroup)))
        {
            localCivEvents.InvokeResourceStorageChanged(group, -maxStorage);
        }
    }
}

public class MainBuildingModule : IBuildingModule
{
    public BuildingType BuildingType => BuildingType.MainBuilding;

    public void Execute(CitizenEntity citizen)
    {
    }

    public override string ToString()
    {
        return "MainBuildingModule: Thats it ";
    }

    public void OnDestroy()
    {
    }
}

public class SettlementBuildingModule : IBuildingModule
{
    public BuildingType BuildingType => BuildingType.SettlementBuilding;

    public void Execute(CitizenEntity citizen)
    {
    }

    public override string ToString()
    {
        return "SettlementBuildingModule: Thats it ";
    }

    public void OnDestroy()
    {
    }
}
