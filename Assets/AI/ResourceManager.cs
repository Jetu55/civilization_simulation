using System;
using System.Collections.Generic;
using UnityEngine;

public class ResourceManager : IDisposable
{
    public Dictionary<ResourceGroup, ResourceStats> GlobalResources { get; private set; } = new Dictionary<ResourceGroup, ResourceStats>();

    public class ResourceStats
    {
        public float Stored;
        public float Income;
        public float Consumption;
        public float Max;
    }

    private LocalCivilizationEvents localCivEvents;
    private byte id;

    public ResourceManager(byte id, LocalCivilizationEvents localCivEvents)
    {
        this.localCivEvents = localCivEvents;
        this.id = id;
        localCivEvents.ResourceChanged += OnResourceChanged;
        localCivEvents.ResourceStorageChanged += OnResourceStorageChanged;
        foreach (ResourceGroup group in Enum.GetValues(typeof(ResourceGroup)))
        {
            GlobalResources[group] = new ResourceStats { Stored = 0, Income = 0, Consumption = 0, Max = 0 };
        }
    }

    public void Dispose()
    {
        localCivEvents.ResourceChanged -= OnResourceChanged;
        localCivEvents.ResourceStorageChanged -= OnResourceStorageChanged;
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

    private void Log()
    {
        string log = $"Id: {id} ";
        foreach (var kvp in GlobalResources)
        {
            log += $"{kvp.Key}: {kvp.Value.Stored} + Max: {kvp.Value.Max} ";
        }
        //Debug.Log(log);
    }
}
