using System.Collections.Generic;
using System;

public class WorkplaceManager : IDisposable
{
    public Dictionary<(BuildingEntity, BuildingType), WorkplaceData> Workplaces = new Dictionary<(BuildingEntity, BuildingType), WorkplaceData>();
    private LocalCivilizationEvents localEvents;

    public struct WorkplaceData
    {
        public int Current;
        public int Max;
    }

    public WorkplaceManager(LocalCivilizationEvents localEvents)
    {
        if (localEvents == null) throw new ArgumentNullException(nameof(localEvents));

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
            Workplaces[key] = new WorkplaceData { Current = value.Current + amount, Max = value.Max };
        }
    }

    private void OnBuildingCreated(BuildingEntity building)
    {
        foreach (BuildingServiceDataSO service in building.BuildingData.Services)
        {
            if (service.MaxWorkplace <= 0) continue; //feleslegesen nem kell structot másolgatni meg keresni
            
            var key = (building, service.ServiceType);
            Workplaces[key] = new WorkplaceData { Current = 0, Max = service.MaxWorkplace };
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
