using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class BuildingRegistry : IDisposable
{
    private CivilizationEvents civEvents;
    private HashSet<BuildingDataSO> unlockedBuildings = new HashSet<BuildingDataSO>();

    public BuildingRegistry(List<BuildingDataSO> defBuildingList, CivilizationEvents civEvents)
    {
        if (defBuildingList == null) throw new ArgumentNullException(nameof(defBuildingList));
        if (civEvents == null) throw new ArgumentNullException(nameof(civEvents));

        foreach (BuildingDataSO building in defBuildingList)
        {
            unlockedBuildings.Add(building);
        }

        this.civEvents = civEvents;

        this.civEvents.BuildingUnlocked += AddNewBuilding;
    }

    private void AddNewBuilding(BuildingDataSO buildingData)
    {
        unlockedBuildings.Add(buildingData);
    }

    public bool TryGetBuilding(BuildingService service, out BuildingDataSO building)
    {
        building = null;
        float maxScore = -1f;
        foreach (BuildingDataSO data in unlockedBuildings)
        {
            if(data.TryGetServiceScore(service, out float score))
            {
                if(score > maxScore)
                {
                    maxScore = score;
                    building = data;
                }
            }
        }
        return building == null;
    }

    public void Dispose()
    {
        civEvents.BuildingUnlocked -= AddNewBuilding;
    }
}
