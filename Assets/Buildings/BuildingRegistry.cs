using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class BuildingRegistry : IDisposable
{
    private GlobalCivilizationEvents civEvents;
    private HashSet<BuildingDataSO> unlockedBuildings = new HashSet<BuildingDataSO>();

    public BuildingRegistry(List<BuildingDataSO> defBuildingList, GlobalCivilizationEvents civEvents)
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
        civEvents.BuildingUnlocked -= AddNewBuilding;
    }
}
