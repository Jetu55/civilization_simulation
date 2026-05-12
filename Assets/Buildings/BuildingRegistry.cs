using System.Collections.Generic;
using System;
using System.Linq;

public class BuildingRegistry : IDisposable
{
    private HashSet<BuildingDataSO> unlockedBuildings = new HashSet<BuildingDataSO>();
    private LocalCivilizationEvents civEvents;

    public BuildingRegistry(List<BuildingDataSO> defBuildingList, LocalCivilizationEvents civEvents)
    {
        if (defBuildingList == null) throw new ArgumentNullException(nameof(defBuildingList));
        if (civEvents == null) throw new ArgumentNullException(nameof(civEvents));

        foreach (BuildingDataSO building in defBuildingList)
        {
            unlockedBuildings.Add(building);
        }

        this.civEvents = civEvents;

        this.civEvents.Research.BuildingUnlocked += AddNewBuilding;
    }

    private void AddNewBuilding(BuildingDataSO buildingData)
    {
        unlockedBuildings.Add(buildingData);
    }

    public void InitWithBuildingManager()
    {
        foreach (BuildingDataSO building in unlockedBuildings)
        {
            civEvents.Research.InvokeNumberOfMaxBuildingsChanged(building, building.MaxBuildingNumber);
        }
    }

    [Obsolete]
    public bool TryGetBuilding(BuildingType type, out BuildingDataSO building)
    {
        building = null;
        float maxScore = -1f;
        foreach (BuildingDataSO data in unlockedBuildings)
        {
            if(data.TryGetServiceScore(type, out float score))
            {
                if (score > maxScore)
                {
                    maxScore = score;
                    building = data;
                }
            }
        }
        return building != null;
    }

    public List<BuildingDataSO> GetBuildingsByType(BuildingType type)
    {
        return unlockedBuildings
            .Where(b => b.HasBuildingType(type))
            .ToList();
    }

    public List<BuildingDataSO> GetResourceGenerationBuildingsBySortedBestScore(ResourceGroup resGroup)
    {
        return unlockedBuildings
            .Where(b => b.HasBuildingType(BuildingType.ResourceGenerator))
            .Select(b => new {
                Building = b,
                Service = b.TryGetService(out ResourceGenerationServiceDataSO service) ? service : null,
            })
            .Where(s => s.Service != null)
            .Select(s => new { 
                s.Building,
                Score = s.Service.GetScore(resGroup)
            })
            .Where(s => s.Score > 0)
            .OrderByDescending(s => s.Score)
            .Select(s => s.Building)
            .ToList();
    }

    public List<BuildingDataSO> GetBuildingsByTypeSortedBestScore(BuildingType type)
    {
        return unlockedBuildings
            .Where(b => b.HasBuildingType(type))
            .Select(b => new
            {
                Building = b,
                Score = b.TryGetServiceScore(type, out float score) ? score : 0f
            })
            .Where(x => x.Score > 0)
            .OrderByDescending(x => x.Score)
            .Select(x => x.Building)
            .ToList();
    }

    public void Dispose()
    {
        civEvents.Research.BuildingUnlocked -= AddNewBuilding;
    }
}
