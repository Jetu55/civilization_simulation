using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlobalCivilizationEvents
{
    public event Action<List<CitizenEntity>> OnSettlementFounded;

    public void InvokeOnSettlementFounded(List<CitizenEntity> list)
    {
        OnSettlementFounded?.Invoke(list);
    }

    public event Action<BuildingDataSO> BuildingUnlocked;

    public void InvokeBuildingUnlocked(BuildingDataSO building)
    {
        BuildingUnlocked?.Invoke(building);
    }
}
