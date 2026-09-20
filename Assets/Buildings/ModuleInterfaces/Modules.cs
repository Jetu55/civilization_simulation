using System.Collections.Generic;
using System.Linq;
using UnityEngine;
public class StorageModule : IStorageModule
{
    private readonly BuildingType type;
    public BuildingType BuildingType => type;

    private readonly LocalCivilizationEvents localCivEvents;
    private readonly IResourceManager resourceManager;
    private readonly float maxStorage;

    public StorageModule(float MaxCapacity, BuildingContext buildingContext, BuildingType type)
    {
        localCivEvents = buildingContext.LocalEvents;
        resourceManager = buildingContext.ResourceManager;
        this.type = type;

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

    public int GetCurrentWorkplacePriority()
    {
        return 0;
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

    //UI TEST

    public string DisplayName => "Storage Module";
    public Dictionary<string, string> GetUIStats()
    {
        Dictionary<string, string> dict = new Dictionary<string, string>();
        dict.Add("Storage Capacity: ", maxStorage.ToString());
        dict.Add("CurrentPriority: ", GetCurrentWorkplacePriority().ToString());
        foreach(ResourceGroup group in System.Enum.GetValues(typeof(ResourceGroup)))
        {
            dict.Add(group.ToString() + ": ", resourceManager.GetCurrentResourceNumber(group).ToString()+"/"+resourceManager.GetCurrentMaxStorage(group).ToString());
        }
        return dict;
    }
}

public class ResourceGeneratorModule : IResourceGeneratorModule
{
    private BuildingType type;
    public BuildingType BuildingType => type;
    private readonly LocalCivilizationEvents localCivEvents;
    private readonly IResourceManager resourceManager;
    private readonly CivilizationCombinedBonus civBonus;

    private readonly float neededWork;
    private float currentWork;
    private readonly IReadOnlyList<ResourceGroupValuePair> resourceYields;
    private readonly List<ResourceGroupValuePair> usageCosts;

    private CitizenAttributeAccumulationData accumulationData;
    private CitizenAttributeWorkModifier workModifier;
    private float minimumTimeBetween;

    private float timeUntilLocked;
    private readonly float productionScale;

    private bool paidUsageCost = false;
    private bool timeLocked => timeUntilLocked > Time.time;
    public bool IsActive => !timeLocked && paidUsageCost;

    public ResourceGeneratorModule(BuildingContext context, float neededWork, IReadOnlyList<ResourceGroupValuePair> resourceYields, float minimumTimeBetween,
        CitizenAttributeAccumulationData accumulationData, CitizenAttributeWorkModifier workModifier, float productionScale,
        List<ResourceGroupValuePair> usageCosts, BuildingType type)
    {
        this.type = type;
        this.localCivEvents = context.LocalEvents;
        this.resourceManager = context.ResourceManager;
        this.civBonus = context.CombinedBonus;

        this.neededWork = neededWork;

        this.resourceYields = resourceYields;
        this.usageCosts = usageCosts;

        this.minimumTimeBetween = minimumTimeBetween;
        this.accumulationData = accumulationData;
        this.workModifier = workModifier;

        this.productionScale = productionScale;

        foreach(var resource in resourceYields)
        {
            localCivEvents.Resource.InvokeResourceProductionChanged(resource.Type, resource.Value / productionScale);
        }
        foreach (var resource in usageCosts)
        {
            localCivEvents.Resource.InvokeResourceConsumptionChanged(resource.Type, resource.Value / productionScale);
        }
    }

    public void Execute(CitizenEntity citizen)
    {
        if (timeLocked || !paidUsageCost) return;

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
            timeUntilLocked = Time.time + minimumTimeBetween;
            paidUsageCost = false;

            //kézzel megpróbáljuk kifizetni, hogy ne akadjon be a taskba az ember
            if (resourceManager.TryRemoveResources(usageCosts))
            {
                paidUsageCost = true;
            }

            foreach (ResourceGroupValuePair resource in resourceYields)
            {
                resourceManager.AddResource(resource.Type, resource.Value * civBonus.CivilizationBonus.Value.ResourceGenerationMultiplier);
            }
        }
    }

    public bool IsReadyForWorker()
    {
        if (paidUsageCost) return true;
        return resourceManager.HaveEnoughResourcesFor(usageCosts);
    }

    public void PayUsageCost()
    {
        if (paidUsageCost || usageCosts.Count == 0 || usageCosts == null)
        {
            paidUsageCost = true;
            return;
        }
        if (resourceManager.TryRemoveResources(usageCosts))
        {
            //Debug.LogError("Most vont le használati pénzt");
            paidUsageCost = true; 
        }
        else Debug.LogError("Nem lehet kifezetni, előtte IsReadyForWorkert kell hívni.");
    }

    public int GetCurrentWorkplacePriority()
    {
        if (!IsReadyForWorker() || timeLocked) return -1;

        StorageLevel worstStorageLevel = StorageLevel.Max;
        foreach(ResourceGroupValuePair resource in resourceYields)
        {
            StorageLevel currentResourceLevel = resourceManager.GetStorageLevel(resource.Type);
            if(worstStorageLevel > currentResourceLevel)
            {
                worstStorageLevel = currentResourceLevel;
            }
        }
        switch (worstStorageLevel)
        {
            case StorageLevel.LT10:
                return Priorities.RGP_LT10;
            case StorageLevel.LT20:
                return Priorities.RGP_LT20;
            case StorageLevel.LT30:
                return Priorities.RGP_LT30;
            case StorageLevel.LT40:
                return Priorities.RGP_LT40;
            case StorageLevel.LT50:
                return Priorities.RGP_LT50;
            case StorageLevel.LT60:
                return Priorities.RGP_LT60;
            case StorageLevel.LT70:
                return Priorities.RGP_LT70;
            case StorageLevel.LT80:
                return Priorities.RGP_LT80;
            case StorageLevel.LT90:
                return Priorities.RGP_LT90;
            case StorageLevel.LT100:
                return Priorities.RGP_LT100;
            case StorageLevel.Max:
                return Priorities.RGP_Max;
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
        string resources = "";
        foreach (var resource in resourceYields)
        {
            resources += resource.String();
        }
        return $"ResourceGenerationModule -> ResourceYields: {resources},  NeededWork/CurrentWork: {neededWork}/{currentWork}, MinimumTimeBetween: {minimumTimeBetween} ";
    }

    //UI TEST

    public string DisplayName => "Resource Generation Module";
    public Dictionary<string, string> GetUIStats()
    {
        Dictionary<string, string> dict = new Dictionary<string, string>();
        dict.Add("Needed Work: ", neededWork.ToString());
        dict.Add("Current Work: ", currentWork.ToString());

        foreach(var resource in resourceYields)
        {
            dict.Add(resource.Type.ToString() + " yield: ", resource.Value.ToString());
        }

        foreach (var resource in usageCosts)
        {
            dict.Add(resource.Type.ToString() + " cost: ", resource.Value.ToString());
        }

        dict.Add("CurrentPriority: ", GetCurrentWorkplacePriority().ToString());
        return dict;
    }
}

public class MainBuildingModule : IBuildingModule
{
    private BuildingType type;
    public BuildingType BuildingType => type;
    public MainBuildingModule(BuildingType type)
    {
        this.type = type;
    }

    public void Execute(CitizenEntity citizen)
    {
    }

    public int GetCurrentWorkplacePriority()
    {
        return 0;
    }

    public override string ToString()
    {
        return "MainBuildingModule: Thats it ";
    }

    public void OnDestroy()
    {
    }

    //UI TEST

    public string DisplayName => "Main Building Module";
    public Dictionary<string, string> GetUIStats()
    {
        return null;
    }
}

public class SettlementBuildingModule : IBuildingModule
{
    private BuildingType type;
    public BuildingType BuildingType => type;
    public SettlementBuildingModule(BuildingType type)
    {
        this.type = type;
    }

    public void Execute(CitizenEntity citizen)
    {
    }

    public int GetCurrentWorkplacePriority()
    {
        return 0;
    }

    public override string ToString()
    {
        return "SettlementBuildingModule: Thats it ";
    }

    public void OnDestroy()
    {
    }

    //UI TEST

    public string DisplayName => "Settlement Building Module";
    public Dictionary<string, string> GetUIStats()
    {
        return null;
    }
}

public class ResidentialBuildingModule : IBuildingModule
{
    private BuildingType type;
    public BuildingType BuildingType => type;
    private LocalCivilizationEvents localEvents;
    float citizenSpawnRateBonus;

    public ResidentialBuildingModule(BuildingContext context, float citizenSpawnRateBonus, BuildingType type)
    {
        this.type = type;
        this.localEvents = context.LocalEvents;
        this.citizenSpawnRateBonus = citizenSpawnRateBonus;

        CivilizationBonusData civBonusData = new CivilizationBonusData(0, 0, 0, citizenSpawnRateBonus);
        localEvents.General.InvokeBuildingBonusAdded(civBonusData);
    }

    public void Execute(CitizenEntity citizen)
    {
    }

    public int GetCurrentWorkplacePriority()
    {
        return 0;
    }

    public override string ToString()
    {
        return $"ResidentialBuildingModule: Increases the number of citizens spawned {citizenSpawnRateBonus*100}% (additive) ";
    }

    public void OnDestroy()
    {
        CivilizationBonusData civBonusData = new CivilizationBonusData(0, 0, 0, -citizenSpawnRateBonus);
        localEvents.General.InvokeBuildingBonusRemoved(civBonusData);
    }

    //UI TEST

    public string DisplayName => "Residential Building Module";
    public Dictionary<string, string> GetUIStats()
    {
        Dictionary<string, string> dict = new Dictionary<string, string>();
        dict.Add("Citizen Spawn Rate Bonus: ", $"+{(citizenSpawnRateBonus*100)}%");

        dict.Add("CurrentPriority: ", GetCurrentWorkplacePriority().ToString());
        return dict;
    }
}
