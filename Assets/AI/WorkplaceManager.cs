using System.Collections.Generic;
using System;

public class WorkplaceManager : IDisposable
{
    public Dictionary<BuildingType, WorkplaceData> Workplaces = new Dictionary<BuildingType, WorkplaceData>();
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

    public void AddWorker(BuildingType type)
    {
        UpdateWorkerCount(type, 1);
    }

    public void RemoveWorker(BuildingType type)
    {
        UpdateWorkerCount(type, -1);
    }

    private void UpdateWorkerCount(BuildingType type, int amount)
    {
        if (Workplaces.TryGetValue(type, out WorkplaceData value))
        {
            WorkplaceData newValue = new WorkplaceData
            {
                Current = value.Current + amount,
                Max = value.Max
            };
            Workplaces[type] = newValue;
        }
    }

    private void OnBuildingCreated(BuildingEntity building)
    {
        foreach (BuildingServiceDataSO service in building.BuildingData.Services)
        {
            if (service.MaxWorkplace <= 0) continue; //feleslegesen nem kell structot másolgatni meg keresni
            if (Workplaces.TryGetValue(service.ServiceType, out WorkplaceData value))
            {
                WorkplaceData newValue = new WorkplaceData
                    { 
                        Current = value.Current,
                        Max = value.Max + service.MaxWorkplace
                    };
                Workplaces[service.ServiceType] = newValue;

            }
            else
            {
                Workplaces[service.ServiceType] = new WorkplaceData { Current = 0, Max = service.MaxWorkplace };
            }
        }
    }

    private void OnBuildingDestroyed(BuildingEntity building)
    {
        foreach (BuildingServiceDataSO service in building.BuildingData.Services)
        {
            if (service.MaxWorkplace <= 0) continue;
            if (Workplaces.TryGetValue(service.ServiceType, out WorkplaceData value))
            {
                WorkplaceData newValue = new WorkplaceData
                {
                    Current = value.Current,
                    Max = value.Max - service.MaxWorkplace
                };

            }
        }
    }
}
