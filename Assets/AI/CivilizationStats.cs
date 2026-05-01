using System;
using UnityEngine;

public class CivilizationStats : IDisposable
{
    public int CitizenCount { get; private set; }
    public int Expansions { get; private set; }

    private readonly CivilizationBaseNeedsSO baseNeeds;
    private readonly LocalCivilizationEvents localEvents;

    public CivilizationStats(CivilizationBaseNeedsSO baseNeeds, LocalCivilizationEvents localEvents)
    {
        if (baseNeeds == null) throw new ArgumentNullException(nameof(baseNeeds));
        if (localEvents == null) throw new ArgumentNullException(nameof(localEvents));

        this.localEvents = localEvents;
        this.baseNeeds = baseNeeds;

        localEvents.Citizen.CitizenRemoved += OnCitizenRemoved;
        localEvents.Citizen.CitizenAdded += OnCitizenAdded;
    }

    public void Dispose()
    {
        localEvents.Citizen.CitizenRemoved -= OnCitizenRemoved;
        localEvents.Citizen.CitizenAdded -= OnCitizenAdded;
    }

    public float RequiredStorageCapacity => CitizenCount * baseNeeds.StorageCapacityPerCitizen;
    public int RequiredExpansion => Mathf.FloorToInt(CitizenCount / baseNeeds.CitizenPerTerritoryExpansion);

    private void OnCitizenAdded(CitizenEntity entity)
    {
        CitizenCount += 1;
    }

    private void OnCitizenRemoved(CitizenEntity entity)
    {
        CitizenCount -= 1;
    }
}
