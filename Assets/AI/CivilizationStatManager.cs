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
    private float previousFoodConsumption = 0f;

    private float averageStrength = 0;
    private int totalStrength = 0;
    public float AverageStrength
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
        private set
        {
            if (totalStrength == value) return;
            totalStrength = value;
        }
    }

    private float averageAgility = 0;
    public float AverageAgility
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

    private float averageIntelligence = 0;
    public float AverageIntelligence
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
    public readonly EventProperty<float> Happiness;

    #region TimedActions
    AutoTimedAction UpdateHappiness;
    void HappinessCalc()
    {
        if(CitizenCount == 0)
        {
            Happiness.Value = 0;
            return;
        }

        float sum = 0;
        for(int i = 0; i < CitizenCount; i++)
        {
            sum += citizens[i].Happiness;
        }
        Happiness.Value = sum / CitizenCount;
    }
    #endregion


    public CivilizationStatManager(CivilizationBaseNeedsSO baseNeeds, LocalCivilizationEvents localEvents, List<CitizenEntity> citizens, CitizenRaceSO race)
    {
        this.baseNeeds = baseNeeds ? baseNeeds : throw new ArgumentNullException(nameof(baseNeeds));
        this.localEvents = localEvents ?? throw new ArgumentNullException(nameof(localEvents));
        this.citizens = citizens ?? throw new ArgumentNullException(nameof(citizens));
        this.race = race ? race : throw new ArgumentNullException(nameof(race));

        Happiness = new EventProperty<float>(100);

        UpdateHappiness = new AutoTimedAction(HappinessCalc, 10, 1, 1.25f);

        localEvents.Citizen.CitizenAdded += OnCitizenAdded;
        localEvents.Citizen.CitizenRemoved += OnCitizenRemoved;
        localEvents.Citizen.CitizenAttributesChanged += OnCitizenAttributesChanged;
    }

    public void UpdateStats()
    {
        UpdateHappiness.Run();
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
    public float MilitaryPower => CitizenCount * 10 + TotalStrength * 1 + TotalAgility * 0.5f; 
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

        AverageStrength = (float)TotalStrength / CitizenCount;
        AverageAgility = (float)TotalAgility / CitizenCount;
        AverageIntelligence = (float)TotalIntelligence / CitizenCount;

        averagesDirty = false;
    }

    private void OnCitizenAdded(CitizenEntity citizen)
    {
        averagesDirty = true;
        TotalStrength += citizen.GetStrength;
        TotalAgility += citizen.GetAgility;
        TotalIntelligence += citizen.GetIntelligence;

        RecalculateFoodConsumption();
    }

    private void OnCitizenRemoved(CitizenEntity citizen)
    {
        averagesDirty = true;
        TotalStrength -= citizen.GetStrength;
        TotalAgility -= citizen.GetAgility;
        TotalIntelligence -= citizen.GetIntelligence;

        RecalculateFoodConsumption();
    }

    private void OnCitizenAttributesChanged(CitizenEntity citizen, AttributeStats delta)
    {
        averagesDirty = true;
        TotalStrength += delta.Strength;
        TotalAgility += delta.Agility;
        TotalIntelligence += delta.Intelligence;

        RecalculateFoodConsumption();
    }

    private void RecalculateFoodConsumption()
    {
        float targetConsumption = CitizenCount * race.Stats.HungerRatePerMinute
                                + TotalStrength * race.AttributeBonusesSO.HungerRateStrengthAdditiveNegativeBonus;

        float delta = targetConsumption - previousFoodConsumption;
        if (Mathf.Approximately(delta, 0f)) return;

        previousFoodConsumption = targetConsumption;
        localEvents.Resource.InvokeResourceConsumptionChanged(ResourceGroup.Food, delta);
    }
}
