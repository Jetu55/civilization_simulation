using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ResourceManager : IDisposable, IResourceManager
{
    public Dictionary<ResourceGroup, ResourceStats> GlobalResources { get; private set; } = new Dictionary<ResourceGroup, ResourceStats>();

    public class ResourceStats
    {
        public float Stored; //currently in storage
        public float Income; //how much is earned per second
        public float Consumption; //how much is consumed per second
        public float Max; //maximum capacity
        public float Pending; //currently anticipated resources that are on the way to the storage
        public float PendingMax; //anticipated maximum capacity with the storages currently under contruction
    }

    private LocalCivilizationEvents localCivEvents;
    private byte id;

    public ResourceManager(LocalCivilizationEvents civEvents, byte Id, bool startWithMaxResources)
    {
        localCivEvents = civEvents;
        localCivEvents.ResourceChanged += OnResourceChanged;
        localCivEvents.ResourceStorageChanged += OnResourceStorageChanged;
        localCivEvents.BlueprintPlaced += OnBlueprintPlaced;
        localCivEvents.BlueprintDestroyed += OnBlueprintDestroyed;
        id = Id;
        foreach (ResourceGroup group in Enum.GetValues(typeof(ResourceGroup)))
        {
            int stored = 0;
            if (startWithMaxResources) stored = 100;
            GlobalResources[group] = new ResourceStats { Stored = stored, Income = 0, Consumption = 0, Max = 0, Pending = 0, PendingMax = 0 };
        }
    }

    public void Dispose()
    {
        localCivEvents.ResourceChanged -= OnResourceChanged;
        localCivEvents.ResourceStorageChanged -= OnResourceStorageChanged;
        localCivEvents.BlueprintPlaced -= OnBlueprintPlaced;
        localCivEvents.BlueprintDestroyed -= OnBlueprintDestroyed;
    }

    public float AddResource(ResourceGroup resGroup, float amount)
    {
        if (!GlobalResources.TryGetValue(resGroup, out ResourceStats stats))
        {
            Debug.LogError($"Nincs inicializálva egy Resource: {resGroup}");
            return 0;
        }
        stats.Stored += amount;
        Log();
        return amount;
    }

    public float RemoveResource(ResourceGroup resGroup, float amount)
    {
        if (!GlobalResources.TryGetValue(resGroup, out ResourceStats stats))
        {
            Debug.LogError($"Nincs inicializálva egy Resource: {resGroup}");
            return 0;
        }
        float removed = Mathf.Min(stats.Stored, amount);
        stats.Stored -= removed;
        Log();
        return removed;
    }

    public void RemoveResources(List<ResourceGroupValuePair> costs)
    {
        foreach (ResourceGroupValuePair cost in costs)
        {
            RemoveResource(cost.Type, cost.Value);
        }
    }

    public void AddResources(List<ResourceGroupValuePair> costs)
    {
        foreach (ResourceGroupValuePair cost in costs)
        {
            AddResource(cost.Type, cost.Value);
        }
    }

    public void AddResourceToPending(ResourceGroup resGroup, float amount)
    {
        if (GlobalResources.TryGetValue(resGroup, out ResourceStats stats))
        {
            stats.Pending += amount;
        }
    }
    public void RemoveResourceFromPending(ResourceGroup resGroup, float amount)
    {
        if (GlobalResources.TryGetValue(resGroup, out ResourceStats stats))
        {
            stats.Pending -= amount;
        }
    }

    public bool HaveEnoughResourceFor(BuildingDataSO building)
    {
        foreach (ResourceGroupValuePair cost in building.ResourceCosts)
        {
            if (GlobalResources.TryGetValue(cost.Type, out ResourceStats value))
            {
                if(value.Stored < cost.Value)
                {
                    return false;
                }
            }
        }
        return true;
    }

    private void OnResourceChanged(ResourceGroup resGroup, float amount)
    {
        if (!GlobalResources.TryGetValue(resGroup, out ResourceStats stats))
        {
            Debug.LogError($"Nincs inicializálva egy Resource: {resGroup}");
            return;
        }
        stats.Stored += amount;
        Log();
    }

    private void OnResourceStorageChanged(ResourceGroup resGroup, float amount)
    {
        if (!GlobalResources.TryGetValue(resGroup, out ResourceStats stats))
        {
            Debug.LogError($"Nincs inicializálva egy Resource: {resGroup}");
            return;
        }
        stats.Max += amount;
        Log();
    }

    private void OnBlueprintPlaced(BlueprintEntity blueprint)
    {
        HandleBlueprintPending(blueprint, true);
    }

    private void OnBlueprintDestroyed(BlueprintEntity blueprint)
    {
        HandleBlueprintPending(blueprint, false);
    }

    private void HandleBlueprintPending(BlueprintEntity blueprint, bool isAdding)
    {
        int multiplier = isAdding ? 1 : -1;
        if (blueprint.buildingDataSO.TryGetService(out StorageServiceDataSO storageService))
        {
            for (int i = 0; i < GlobalResources.Count; i++)
            {
                GlobalResources.ElementAt(i).Value.PendingMax += (storageService.MaxCapacity * multiplier);
            }
        }
    }

    private void Log()
    {
        string log = $"Id: {id} ";
        foreach (var kvp in GlobalResources)
        {
            log += $"{kvp.Key}: {kvp.Value.Stored} (P:{kvp.Value.Pending}) / {kvp.Value.Max} (P:{kvp.Value.PendingMax}), ";
        }
        //Debug.Log(log);
    }

    public void TESTLog()
    {
        Log();
    }
}
