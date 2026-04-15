using System;
using System.Collections.Generic;
using UnityEngine;

public class ResourceManager : IDisposable, IResourceManager
{
    public Dictionary<ResourceGroup, ResourceStats> GlobalResources { get; private set; } = new Dictionary<ResourceGroup, ResourceStats>();

    public class ResourceStats
    {
        public float Stored;
        public float Income;
        public float Consumption;
        public float Max;
        public float Pending;
    }

    private LocalCivilizationEvents localCivEvents;
    private ITaskSubmitter submitter;
    private byte id;

    public ResourceManager(LocalCivilizationEvents civEvents, ITaskSubmitter submitter, byte Id)
    {
        localCivEvents = civEvents;
        this.submitter = submitter;
        localCivEvents.ResourceChanged += OnResourceChanged;
        localCivEvents.ResourceStorageChanged += OnResourceStorageChanged;
        foreach (ResourceGroup group in Enum.GetValues(typeof(ResourceGroup)))
        {
            GlobalResources[group] = new ResourceStats { Stored = 0, Income = 0, Consumption = 0, Max = 0, Pending = 0 };
        }
    }

    public void UpdateManager()
    {
        foreach (var kvp in GlobalResources)
        {
            float max = kvp.Value.Max;
            float emptySpace = max - (kvp.Value.Pending + kvp.Value.Stored);
            while(emptySpace > 0)
            {
                int priority = 1;
                if (emptySpace > max * 0.95f)
                {
                    priority = 34;
                }
                else if (emptySpace > max * 0.75f)
                {
                    priority = 21;
                }
                else if (emptySpace > max * 0.5f)
                {
                    priority = 8;
                }
                else if (emptySpace > max * 0.25f)
                {
                    priority = 3;
                }
                GatherResourceTask task = new GatherResourceTask(kvp.Key, priority);
                task.Start(submitter);
                kvp.Value.Pending += 10;
                emptySpace -= 10; //ide később majd a citizenek átlagából kell a szám
            }
        }
    }

    public void Dispose()
    {
        localCivEvents.ResourceChanged -= OnResourceChanged;
        localCivEvents.ResourceStorageChanged -= OnResourceStorageChanged;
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
            log += $"{kvp.Key}: {kvp.Value.Stored} / {kvp.Value.Max}, ";
        }
        Debug.Log(log);
    }
}
