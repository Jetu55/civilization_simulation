using System.Collections.Generic;
using System;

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

    public void Dispose()
    {
        civEvents.Research.BuildingUnlocked -= AddNewBuilding;
    }
}
