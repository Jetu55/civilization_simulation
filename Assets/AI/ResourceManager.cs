using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ResourceManager : IDisposable, IResourceManager
{
    public Dictionary<ResourceGroup, ResourceStats> GlobalResources { get; private set; } = new Dictionary<ResourceGroup, ResourceStats>();

    public class ResourceStats
    {
        private readonly CivilizationCombinedBonus bonus;

        public float Stored; //currently in storage

        public float DefProduction; //the default amount earned per minute without bonuses
        public float Production => DefProduction * bonus.CivilizationBonus.Value.ResourceGenerationMultiplier; //how much is earned per minute with bonuses
        public float DefProductionPending; //anticipated production (based on current buildings under construction etc.)
        public float ProductionPending => DefProductionPending * bonus.CivilizationBonus.Value.ResourceGenerationMultiplier;

        public float DefConsumption; //the default amount consumed per minute without bonuses
        public float Consumption => DefConsumption; //how much is consumed per minute with bonuses
        public float DefConsumptionPending;
        public float ConsumptionPending => DefConsumptionPending * bonus.CivilizationBonus.Value.ResourceGenerationMultiplier;

        public float DefMaxStorage; //maximum capacity without bonuses
        public float MaxStorage => DefMaxStorage * bonus.CivilizationBonus.Value.StorageCapacityMultiplier; //maximum capacity with bonuses
        public float PendingResources; //currently anticipated resources that are on the way to the storage
        public float DefPendingMaxStorage; //anticipated maximum capacity with the storages currently under contruction without bonuses
        public float PendingMaxStorage => DefPendingMaxStorage * bonus.CivilizationBonus.Value.StorageCapacityMultiplier; //anticipated maximum capacity with the storages currently under contruction with bonuses

        public float Reserved;

        public ResourceStats(CivilizationCombinedBonus bonus)
        {
            this.bonus = bonus;
        }
    }

    private readonly LocalCivilizationEvents localCivEvents;
    private readonly byte id;

    public ResourceManager(LocalCivilizationEvents civEvents, byte Id, bool startWithMaxResources, CivilizationCombinedBonus bonus)
    {
        localCivEvents = civEvents;
        localCivEvents.Resource.ResourceChanged += OnResourceChanged;
        localCivEvents.Resource.ResourceStorageChanged += OnResourceStorageChanged;
        localCivEvents.Resource.ResourceConsumptionChanged += OnResourceConsumptionChanged;
        localCivEvents.Resource.ResourceProductionChanged += OnResourceProductionChanged;
        localCivEvents.BlueprintPlaced += OnBlueprintPlaced;
        localCivEvents.BlueprintDestroyed += OnBlueprintDestroyed;
        id = Id;
        foreach (ResourceGroup group in Enum.GetValues(typeof(ResourceGroup)))
        {
            int stored = 0;
            if (startWithMaxResources) stored = 50;
            GlobalResources[group] = new ResourceStats(bonus) { Stored = stored, DefProduction = 0, DefConsumption = 0, DefMaxStorage = 0, PendingResources = 0, DefPendingMaxStorage = 0, DefConsumptionPending = 0, DefProductionPending = 0 };
        }
    }

    public void Dispose()
    {
        localCivEvents.Resource.ResourceChanged -= OnResourceChanged;
        localCivEvents.Resource.ResourceStorageChanged -= OnResourceStorageChanged;
        localCivEvents.Resource.ResourceConsumptionChanged -= OnResourceConsumptionChanged;
        localCivEvents.Resource.ResourceProductionChanged -= OnResourceProductionChanged;
        localCivEvents.BlueprintPlaced -= OnBlueprintPlaced;
        localCivEvents.BlueprintDestroyed -= OnBlueprintDestroyed;
        GlobalResources.Clear();
    }

    public ResourceGroupValuePairStruct GetMostResourcePair()
    {
        ResourceGroup maxGroup = ResourceGroup.Wood;
        float maxValue = -1;
        foreach(var kvp in GlobalResources)
        {
            if(kvp.Value.Stored > maxValue)
            {
                maxValue = kvp.Value.Stored;
                maxGroup = kvp.Key;
            }
        }
        return new ResourceGroupValuePairStruct(maxGroup, maxValue);
    }

    public StorageLevel GetStorageLevel(ResourceGroup resGroup)
    {
        if (!GlobalResources.TryGetValue(resGroup, out ResourceStats stats))
        {
            Debug.LogError($"Nincs inicializálva egy Resource: {resGroup}");
            return StorageLevel.Max;
        }

        float current = stats.Stored + stats.PendingResources;

        if (stats.MaxStorage <= 0)
        {
            Debug.LogError($"MaxStorage 0 vagy kevesebb: {resGroup}");
            return StorageLevel.Max;
        }

        float percent = Mathf.Clamp01(current / stats.MaxStorage);

        if (percent >= 1f) return StorageLevel.Max;

        int level = Mathf.FloorToInt(percent * 10f);

        return (StorageLevel)level;
    }

    public float GetCurrentResourceNumber(ResourceGroup resGroup)
    {
        return GlobalResources[resGroup].Stored;
    }

    public float GetCurrentMaxStorage(ResourceGroup resGroup)
    {
        return GlobalResources[(resGroup)].MaxStorage;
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

    public bool TryRemoveResource(ResourceGroup group, float amount)
    {
        if (!GlobalResources.TryGetValue(group, out ResourceStats stats))
        {
            Debug.LogError($"Nincs inicializálva egy Resource: {group}");
            return false;
        }
        if (amount > stats.Stored)
        {
            return false;
        }

        RemoveResource(group, amount);
        return true;
    }

    public bool TryRemoveResources(List<ResourceGroupValuePair> costs)
    {
        if (costs == null || costs.Count == 0) return true;
        foreach (ResourceGroupValuePair cost in costs)
        {
            if (!GlobalResources.TryGetValue(cost.Type, out ResourceStats stats))
            {
                Debug.LogError($"Nincs inicializálva egy Resource: {cost.Type}");
                return false;
            }
            if(cost.Value > stats.Stored)
            {
                return false;
            }
        }

        RemoveResources(costs);
        return true;
    }

    public void AddResourceToPending(ResourceGroup resGroup, float amount)
    {
        if (GlobalResources.TryGetValue(resGroup, out ResourceStats stats))
        {
            stats.PendingResources += amount;
        }
    }
    public void RemoveResourceFromPending(ResourceGroup resGroup, float amount)
    {
        if (GlobalResources.TryGetValue(resGroup, out ResourceStats stats))
        {
            stats.PendingResources -= amount;
        }
    }

    public bool HaveEnoughResourcesFor(List<ResourceGroupValuePair> costs)
    {
        foreach (ResourceGroupValuePair cost in costs)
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

    public bool TryReserveResource(ResourceGroup reservedType, float reservedAmount)
    {
        if(GlobalResources.TryGetValue(reservedType, out ResourceStats resourceStat))
        {
            if(resourceStat.Stored >= reservedAmount)
            {
                resourceStat.Stored -= reservedAmount;
                resourceStat.Reserved += reservedAmount;
                return true;
            }
        }
        return false;
    }

    public void ReleaseReservedResource(ResourceGroup type, float amount)
    {
        if (GlobalResources.TryGetValue(type, out ResourceStats stats))
        {
            float released = Mathf.Min(stats.Reserved, amount);
            stats.Reserved -= released;
            stats.Stored += released;
        }
    }

    public void ConsumeReservedResource(ResourceGroup type, float amount)
    {
        if (GlobalResources.TryGetValue(type, out ResourceStats stats))
        {
            stats.Reserved = Mathf.Max(0f, stats.Reserved - amount);
        }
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
        stats.DefMaxStorage += amount;
        Log();
    }

    private void OnResourceConsumptionChanged(ResourceGroup resGroup, float amount)
    {
        if (!GlobalResources.TryGetValue(resGroup, out ResourceStats stats))
        {
            Debug.LogError($"Nincs inicializálva egy Resource: {resGroup}");
            return;
        }
        stats.DefConsumption += amount;
        Log();
    }

    private void OnResourceProductionChanged(ResourceGroup resGroup, float amount)
    {
        if (!GlobalResources.TryGetValue(resGroup, out ResourceStats stats))
        {
            Debug.LogError($"Nincs inicializálva egy Resource: {resGroup}");
            return;
        }
        stats.DefProduction += amount;
        Log();
    }

    //Ezeket a blueprint kezeléseket meglehetne oldani majd interfésszel a moduljaikon
    //és akkor a BuildingDataSO tudja összesíteni azt és akkor nem kell típuslekérdezés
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
        if (blueprint.BuildingData.TryGetService(out StorageServiceDataSO storageService))
        {
            for (int i = 0; i < GlobalResources.Count; i++)
            {
                GlobalResources.ElementAt(i).Value.DefPendingMaxStorage += (storageService.MaxCapacity * multiplier);
            }
        }
        if (blueprint.BuildingData.TryGetService(out ResourceGenerationServiceDataSO generator))
        {
            for (int i = 0; i < generator.ResourceYields.Count; i++)
            {
                GlobalResources[generator.ResourceYields.ElementAt(i).Type].DefProductionPending += (generator.GetEstimatedProduction(generator.ResourceYields.ElementAt(i).Type) * multiplier);
            }
        }
    }

    private void Log()
    {
        //string log = $"Id: {id} ";
        //foreach (var kvp in GlobalResources)
        //{
        //    log += $"{kvp.Key}: <color=green><b>{kvp.Value.Stored}</b></color> (P:<b><i>{kvp.Value.PendingResources}</i></b>) / {kvp.Value.MaxStorage} (P:{kvp.Value.PendingMaxStorage}), ";
        //}
        //Debug.Log(log);
    }

    private void FancyLog()
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();

        sb.AppendLine($"========== Resource Manager | Id: {id} ==========");

        foreach (var kvp in GlobalResources)
        {
            ResourceGroup resource = kvp.Key;
            ResourceStats stats = kvp.Value;

            sb.AppendLine($"[{resource}]");
            sb.AppendLine($"  Stored             : {stats.Stored}");

            sb.AppendLine($"  Production         : {stats.Production}/min");
            sb.AppendLine($"  Production Pending : {stats.ProductionPending}/min");

            sb.AppendLine($"  Consumption        : {stats.Consumption}/min");
            sb.AppendLine($"  Consumption Pending: {stats.ConsumptionPending}/min");

            sb.AppendLine($"  Max Capacity       : {stats.MaxStorage}");
            sb.AppendLine($"  Pending Resources  : {stats.PendingResources}");
            sb.AppendLine($"  Pending Max        : {stats.PendingMaxStorage}");

            sb.AppendLine("----------------------------------------");
        }

        Debug.Log(sb.ToString());
    }

    public void TESTLog()
    {
        FancyLog();
    }
}
