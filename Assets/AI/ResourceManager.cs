using System;
using System.Collections.Generic;
using UnityEngine;

public class ResourceManager : IDisposable, IResourceManager
{
    public Dictionary<ResourceGroup, ResourceStats> GlobalResources { get; private set; } = new Dictionary<ResourceGroup, ResourceStats>();
    private readonly Dictionary<ICitizenTask, TaskData> pendingRequests = new Dictionary<ICitizenTask, TaskData>();

    public class ResourceStats
    {
        public float Stored;
        public float Income;
        public float Consumption;
        public float Max;
        public float Pending;
    }

    private struct TaskData
    {
        public ResourceGroup ResGroup;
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
        id = Id;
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

                float pendingAmount = 10; //ide később majd a citizenek átlagából számított szám kell

                SubmitNewRequest(task, kvp.Key, pendingAmount);
                kvp.Value.Pending += pendingAmount;
                emptySpace -= pendingAmount;
            }
        }
    }

    private void SubmitNewRequest(ICitizenTask task, ResourceGroup resGroup, float pendingAmount)
    {
        task.OnTaskEnded += OnRequestEnded;
        TaskData newTaskData = new TaskData { ResGroup = resGroup, Pending = pendingAmount };
        pendingRequests[task] = newTaskData;
        task.Start(submitter);
    }
    
    private void OnRequestEnded(ICitizenTask task, TaskResult result)
    {
        task.OnTaskEnded -= OnRequestEnded;
        if(pendingRequests.TryGetValue(task, out TaskData value))
        {
            //Akárhogy ér véget a task, a pendinget ki kell szedni
            GlobalResources[value.ResGroup].Pending -= value.Pending;
            pendingRequests.Remove(task);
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

    public void RemoveResources(List<ResourceCost> costs)
    {
        foreach (ResourceCost cost in costs)
        {
            RemoveResource(cost.Type, cost.Cost);
        }
    }

    public void AddResources(List<ResourceCost> costs)
    {
        foreach (ResourceCost cost in costs)
        {
            AddResource(cost.Type, cost.Cost);
        }
    }

    public bool HaveEnoughResourceFor(BuildingDataSO building)
    {
        foreach (ResourceCost cost in building.ResourceCosts)
        {
            if(GlobalResources.TryGetValue(cost.Type, out ResourceStats value))
            {
                if(value.Stored < cost.Cost)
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
