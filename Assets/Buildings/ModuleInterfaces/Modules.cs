using System.Collections.Generic;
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

public class FarmModule : IFarmModule
{
    const float AGILITY_ACCUMULATION_POINT = 0.5f;

    public BuildingType BuildingType => BuildingType.Farm;
    private LocalCivilizationEvents localCivEvents;
    private IResourceManager resourceManager;

    private float neededWork;
    private float currentWork;
    private IReadOnlyList<ResourceGroupValuePair> resourceYields;
    private float minimumTimeBetween;

    private float timeUntilLocked;

    public FarmModule(BuildingContext context, float neededWork, IReadOnlyList<ResourceGroupValuePair> resourceYields, float minimumTimeBetween
        )
    {
        this.localCivEvents = context.LocalEvents;
        this.resourceManager = context.ResourceManager;

        this.neededWork = neededWork;
        this.resourceYields = resourceYields;
        this.minimumTimeBetween = minimumTimeBetween;
    }

    public void Execute(CitizenEntity citizen)
    {
        if (timeUntilLocked > Time.realtimeSinceStartup) return;
        float deltaTime = Time.deltaTime;
        currentWork += (citizen.GetAgility + citizen.GetIntelligence * 0.1f) * deltaTime;
        citizen.AddAgilityAccumulation(AGILITY_ACCUMULATION_POINT * deltaTime);
        if (currentWork > neededWork)
        {
            currentWork = 0;
            timeUntilLocked = Time.realtimeSinceStartup + minimumTimeBetween;
            foreach (ResourceGroupValuePair resource in resourceYields)
            {
                resourceManager.AddResource(resource.Type, resource.Value);
            }
        }
    }

    public void OnDestroy()
    {

    }

    public override string ToString()
    {
        return $"FarmModule -> ResourceYields: {resourceYields.Sum(kvp => kvp.Value)},  NeededWork: {neededWork}, MinimumTimeBetween: {minimumTimeBetween} ";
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
