using System.Collections.Generic;
using System.Linq;
using UnityEngine;
public class StorageModule : IStorageModule
{
    public BuildingType BuildingType => BuildingType.Storage;
    private readonly LocalCivilizationEvents localCivEvents;
    private readonly IResourceManager resourceManager;
    private readonly float maxStorage;

    public StorageModule(float MaxCapacity, BuildingContext buildingContext)
    {
        localCivEvents = buildingContext.LocalEvents;
        resourceManager = buildingContext.ResourceManager;
        foreach (ResourceGroup group in System.Enum.GetValues(typeof(ResourceGroup)))
        {
            localCivEvents.Resource.InvokeResourceStorageChanged(group, MaxCapacity);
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

    public int GetCurrentWorkplacePriority(BuildingContext context)
    {
        return -1;
    }

    public override string ToString()
    {
        return $"StorageModule: {maxStorage} Storage space ";
    }

    public void OnDestroy()
    {
        foreach (ResourceGroup group in System.Enum.GetValues(typeof(ResourceGroup)))
        {
            localCivEvents.Resource.InvokeResourceStorageChanged(group, -maxStorage);
        }
    }
}

public class ResourceGeneratorModule : IResourceGeneratorModule
{
    public BuildingType BuildingType => BuildingType.ResourceGenerator;
    private readonly LocalCivilizationEvents localCivEvents;
    private readonly IResourceManager resourceManager;
    private readonly CivilizationCombinedBonus civBonus;

    private readonly float neededWork;
    private float currentWork;
    private readonly IReadOnlyList<ResourceGroupValuePair> resourceYields;
    private CitizenAttributeAccumulationData accumulationData;
    private CitizenAttributeWorkModifier workModifier;
    private float minimumTimeBetween;

    private float timeUntilLocked;
    private readonly float productionScale;

    public ResourceGeneratorModule(BuildingContext context, float neededWork, IReadOnlyList<ResourceGroupValuePair> resourceYields, float minimumTimeBetween,
        CitizenAttributeAccumulationData accumulationData, CitizenAttributeWorkModifier workModifier, float productionScale)
    {
        this.localCivEvents = context.LocalEvents;
        this.resourceManager = context.ResourceManager;
        this.civBonus = context.CombinedBonus;

        this.neededWork = neededWork;
        this.resourceYields = resourceYields;
        this.minimumTimeBetween = minimumTimeBetween;
        this.accumulationData = accumulationData;
        this.workModifier = workModifier;

        this.productionScale = productionScale;

        foreach(var resource in resourceYields)
        {
            localCivEvents.Resource.InvokeResourceProductionChanged(resource.Type, resource.Value / productionScale);
        }
    }

    public void Execute(CitizenEntity citizen)
    {
        if (timeUntilLocked > Time.realtimeSinceStartup) return;

        float deltaTime = Time.deltaTime;
        float workDone = 1 +
            (citizen.GetStrength * workModifier.StrengthMultiplier +
            citizen.GetAgility * workModifier.AgilityMultiplier +
            citizen.GetIntelligence * workModifier.IntelligenceMultiplier)/10;
        currentWork += workDone * deltaTime;

        if(accumulationData.StrengthAccumulation >= 0)
        {
            citizen.AddStrengthAccumulation(accumulationData.StrengthAccumulation * deltaTime);
        }
        if (accumulationData.AgilityAccumulation >= 0)
        {
            citizen.AddAgilityAccumulation(accumulationData.AgilityAccumulation * deltaTime);
        }
        if (accumulationData.IntelligenceAccumulation >= 0)
        {
            citizen.AddIntelligenceAccumulation(accumulationData.IntelligenceAccumulation * deltaTime);
        }


        if (currentWork > neededWork)
        {
            currentWork = 0;
            timeUntilLocked = Time.realtimeSinceStartup + minimumTimeBetween;
            foreach (ResourceGroupValuePair resource in resourceYields)
            {
                resourceManager.AddResource(resource.Type, resource.Value * civBonus.CivBonusData.ResourceGenerationMultiplier);
            }
        }
    }

    public int GetCurrentWorkplacePriority(BuildingContext context)
    {
        StorageLevel worstStorageLevel = StorageLevel.Max;
        foreach(ResourceGroupValuePair resource in resourceYields)
        {
            StorageLevel currentResourceLevel = context.ResourceManager.GetStorageLevel(resource.Type);
            if(worstStorageLevel > currentResourceLevel)
            {
                worstStorageLevel = currentResourceLevel;
            }
        }
        switch (worstStorageLevel)
        {
            case StorageLevel.LT10:
                return 35;
            case StorageLevel.LT20:
                return 22;
            case StorageLevel.LT30:
                return 18;
            case StorageLevel.LT40:
                return 14;
            case StorageLevel.LT50:
                return 11;
            case StorageLevel.LT60:
                return 9;
            case StorageLevel.LT70:
                return 7;
            case StorageLevel.LT80:
                return 5;
            case StorageLevel.LT90:
                return 3;
            case StorageLevel.LT100:
                return 1;
            case StorageLevel.Max:
            default:
                return 0;
        }
    }

    public void OnDestroy()
    {
        foreach (var resource in resourceYields)
        {
            localCivEvents.Resource.InvokeResourceProductionChanged(resource.Type, -resource.Value / productionScale);
        }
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

    public int GetCurrentWorkplacePriority(BuildingContext context)
    {
        return -1;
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

    public int GetCurrentWorkplacePriority(BuildingContext context)
    {
        return -1;
    }

    public override string ToString()
    {
        return "SettlementBuildingModule: Thats it ";
    }

    public void OnDestroy()
    {
    }
}
