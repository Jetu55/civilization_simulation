using System.Collections.Generic;
using System;

public class WorkplaceManager : IDisposable
{
    public Dictionary<(BuildingEntity, BuildingType), WorkplaceData> Workplaces = new Dictionary<(BuildingEntity, BuildingType), WorkplaceData>();
    readonly LocalCivilizationEvents localEvents;

    public readonly struct WorkplaceData
    {
        public readonly int Current;
        public readonly int Max;

        public readonly bool IsFull => Current >= Max;
        public readonly int RemainingSpace => Max - Current;

        public WorkplaceData(int current, int max)
        {
            Current = current;
            Max = max;
        }
    }

    public WorkplaceManager(LocalCivilizationEvents localEvents)
    {
        this.localEvents = localEvents ?? throw new ArgumentNullException(nameof(localEvents));

        localEvents.BuildingCreated += OnBuildingCreated;
        localEvents.BuildingDestroyed += OnBuildingDestroyed;
    }

    public void Dispose()
    {
        localEvents.BuildingCreated -= OnBuildingCreated;
        localEvents.BuildingDestroyed -= OnBuildingDestroyed;
    }

    public void AddWorker((BuildingEntity, BuildingType) key)
    {
        UpdateWorkerCount(key, 1);
    }

    public void RemoveWorker((BuildingEntity, BuildingType) key)
    {
        UpdateWorkerCount(key, -1);
    }

    private void UpdateWorkerCount((BuildingEntity, BuildingType) key, int amount)
    {
        if (Workplaces.TryGetValue(key, out WorkplaceData value))
        {
            Workplaces[key] = new WorkplaceData(value.Current + amount, value.Max);
        }
    }

    private void OnBuildingCreated(BuildingEntity building)
    {
        foreach (BuildingServiceDataSO service in building.BuildingData.Services)
        {
            if (service.MaxWorkplace <= 0) continue; //feleslegesen nem kell structot másolgatni meg keresni
            
            var key = (building, service.ServiceType);
            Workplaces[key] = new WorkplaceData(0, service.MaxWorkplace);
        }
    }

    private void OnBuildingDestroyed(BuildingEntity building)
    {
        foreach (BuildingServiceDataSO service in building.BuildingData.Services)
        {
            if (service.MaxWorkplace <= 0) continue;

            var key = (building, service.ServiceType);
            Workplaces.Remove(key);
        }
    }
}
