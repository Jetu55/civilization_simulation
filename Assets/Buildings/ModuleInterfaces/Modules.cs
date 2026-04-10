using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StorageModule : IStorageModule, IStoreSeperated
{
    public Dictionary<ResourceGroup, float> StoredResources { get; private set; } = new Dictionary<ResourceGroup, float>();
    public float CurrentCapacity => StoredResources.Values.Sum();
    public float MaxCapacityPerResource { get; private set; }

    public BuildingType BuildingType => BuildingType.Storage;
    private LocalCivilizationEvents localCivEvents;

    public StorageModule(float MaxCapacity, BuildingContext buildingContext)
    {
        this.MaxCapacityPerResource = MaxCapacity;
        this.localCivEvents = buildingContext.LocalEvents;
        foreach (ResourceGroup group in System.Enum.GetValues(typeof(ResourceGroup)))
        {
            localCivEvents.InvokeResourceStorageChanged(group, MaxCapacity);
        }
    }

    // Returns the amount that was added to the storage
    public float AddResource(ResourceGroup group, float amount)
    {
        if (!StoredResources.ContainsKey(group))
        {
            StoredResources[group] = 0;
        }
        float freeSpace = MaxCapacityPerResource - StoredResources[group];
        float resourceAdded = Mathf.Min(amount, freeSpace);
        StoredResources[group] += resourceAdded;
        localCivEvents.InvokeResourceChanged(group, resourceAdded);
        return resourceAdded;
    }

    public float RemoveResource(ResourceGroup group, float requestedAmount)
    {
        if (!StoredResources.ContainsKey(group)) return 0;
        else if (StoredResources[group] <= 0)
        {
            StoredResources.Remove(group);
            return 0;
        }
        float removedAmount = Mathf.Min(StoredResources[group], requestedAmount);
        StoredResources[group] -= removedAmount;
        localCivEvents.InvokeResourceChanged(group, -removedAmount);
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
        string desc = "StorageModule: ";
        if (StoredResources.Count == 0) return desc + "Empty ";
        else
        {
            for (int i = 0; i < StoredResources.Count; i++)
            {
                ResourceGroup group = StoredResources.ElementAt(i).Key;
                float value = StoredResources.ElementAt(i).Value;

                desc += $"{group}: {value}/{MaxCapacityPerResource}";
                if (i < StoredResources.Count - 1) desc += ", ";
            }
        }
        return desc;
    }

    public void OnDestroy()
    {
        foreach (var kvp in StoredResources)
        {
            localCivEvents.InvokeResourceChanged(kvp.Key, -kvp.Value);
            localCivEvents.InvokeResourceStorageChanged(kvp.Key, -MaxCapacityPerResource);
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
