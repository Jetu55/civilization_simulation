using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CivilizationStats
{
    public int CitizenCount { get; private set; }

    private CivilizationBaseNeedsSO baseNeeds;


    public CivilizationStats(CivilizationBaseNeedsSO baseNeeds)
    {
        this.baseNeeds = baseNeeds;
    }

    public float GetRequiredStorageCapacity()
    {
        return CitizenCount * baseNeeds.StorageCapacityPerCitizen;
    }

    public void AddCitizen(int i)
    {
        CitizenCount += i;
    }

    public void RemoveCitizen(int i)
    {
        CitizenCount -= i;
    }
}
