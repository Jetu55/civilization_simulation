using System;
using System.Collections.Generic;
using UnityEngine;

public class CivilizationStatManager : IDisposable
{
    private List<CitizenEntity> citizens;
    public int CitizenCount => citizens.Count;
    public int Expansions { get; private set; }

    private readonly CivilizationBaseNeedsSO baseNeeds;
    private readonly LocalCivilizationEvents localEvents;
    private readonly CitizenRaceSO race;

    private bool averagesDirty = false;

    private int averageStrength = 0;
    private int totalStrength = 0;
    public int AverageStrength
    { 
        get
        {
            if (averagesDirty) CalculateAverageCitizenAttributes();
            return averageStrength;
        }
        private set
        {
            averageStrength = value;
        }
    }
    public int TotalStrength
    {
        get => totalStrength;
        set
        {
            totalStrength = value;

            float amount = race.Stats.HungerRatePerMinute + totalStrength * race.AttributeBonusesSO.HungerRateStrengthAdditiveNegativeBonus;
            localEvents.Resource.InvokeResourceConsumptionChanged(ResourceGroup.Food, amount);
        }
    }

    private int averageAgility = 0;
    public int AverageAgility
    {
        get
        {
            if (averagesDirty) CalculateAverageCitizenAttributes();
            return averageAgility;
        }
        private set
        {
            averageAgility = value;
        }
    }
    public int TotalAgility { get; private set; }

    private int averageIntelligence = 0;
    public int AverageIntelligence
    {
        get
        {
            if (averagesDirty) CalculateAverageCitizenAttributes();
            return averageIntelligence;
        }
        private set
        {
            averageIntelligence = value;
        }
    }
    public int TotalIntelligence { get; private set; }

    public CivilizationStatManager(CivilizationBaseNeedsSO baseNeeds, LocalCivilizationEvents localEvents, List<CitizenEntity> citizens, CitizenRaceSO race)
    {
        if (baseNeeds == null) throw new ArgumentNullException(nameof(baseNeeds));
        if (localEvents == null) throw new ArgumentNullException(nameof(localEvents));
        if (citizens == null) throw new ArgumentNullException(nameof(citizens));
        if (race == null) throw new ArgumentNullException(nameof(race));

        this.localEvents = localEvents;
        this.baseNeeds = baseNeeds;
        this.citizens = citizens;

        localEvents.Citizen.CitizenAdded += OnCitizenAdded;
        localEvents.Citizen.CitizenRemoved += OnCitizenRemoved;
        localEvents.Citizen.CitizenAttributesChanged += OnCitizenAttributesChanged;
        this.race = race;
    }

    public void UpdateStats()
    {
        
    }

    public void Dispose()
    {
        localEvents.Citizen.CitizenAdded -= OnCitizenAdded;
        localEvents.Citizen.CitizenRemoved -= OnCitizenRemoved;
        localEvents.Citizen.CitizenAttributesChanged -= OnCitizenAttributesChanged;
    }
    //Needs queries
    public float RequiredStorageCapacity => CitizenCount * baseNeeds.StorageCapacityPerCitizen;
    public int RequiredExpansion => Mathf.FloorToInt(CitizenCount / baseNeeds.CitizenPerTerritoryExpansion);
    public int RequiredResidencies => Mathf.FloorToInt(CitizenCount / baseNeeds.CitizenPerHousing);
    //Needs queries end
    public float GetAverageCarryCapacity()
    {
        return race.Stats.ResourceCapacity + race.AttributeBonusesSO.ResourceCapacityStrengthBonus * AverageStrength;
    }

    private void CalculateAverageCitizenAttributes()
    {
        if (CitizenCount == 0)
        {
            AverageStrength = 0;
            AverageAgility = 0;
            AverageIntelligence = 0;
            return;
        }

        AverageStrength = TotalStrength / CitizenCount;
        AverageAgility = TotalAgility / CitizenCount;
        AverageIntelligence = TotalIntelligence / CitizenCount;
    }

    private void OnCitizenAdded(CitizenEntity citizen)
    {
        averagesDirty = true;
        TotalStrength += citizen.GetStrength;
        TotalAgility += citizen.GetAgility;
        TotalIntelligence += citizen.GetIntelligence;
    }

    private void OnCitizenRemoved(CitizenEntity citizen)
    {
        averagesDirty = true;
        TotalStrength -= citizen.GetStrength;
        TotalAgility -= citizen.GetAgility;
        TotalIntelligence -= citizen.GetIntelligence;
    }

    private void OnCitizenAttributesChanged(CitizenEntity citizen, CitizenStatsDelta delta)
    {
        averagesDirty = true;
        TotalStrength += delta.StrengthDelta;
        TotalAgility += delta.AgilityDelta;
        TotalIntelligence += delta.IntelligenceDelta;
    }
}
