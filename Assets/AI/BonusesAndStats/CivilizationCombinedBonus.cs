using System;
using System.Collections.Generic;
using UnityEngine;

public class CivilizationCombinedBonus : IDisposable
{
    public EventProperty<CitizenBonusData> CitizenBonus { get; private set; }

    public EventProperty<CivilizationBonusData> CivilizationBonus { get; private set; }

    readonly LocalCivilizationEvents localEvents;

    public CivilizationCombinedBonus(LocalCivilizationEvents localEvents)
    {
        this.localEvents = localEvents;

        CitizenBonus = new EventProperty<CitizenBonusData>(CitizenBonusData.One);
        CivilizationBonus = new EventProperty<CivilizationBonusData>(CivilizationBonusData.One);

        CitizenBonus.OnValueChanged += OnCitizenDataChanged;
        CivilizationBonus.OnValueChanged += OnCivilizationDataChanged;
    }

    public void AddBonusProvider(ICitizenBonusProvider provider)
    {
        CitizenBonus.Value += provider.CitizenBonusData;

        provider.BonusChanged += OnCitizenBonusChanged;
        provider.Disposed += OnCitizenProviderDisposed;
    }

    public void AddBonusProvider(ICivilizationBonusProvider provider)
    {
        CivilizationBonus.Value += provider.CivBonusData;

        provider.BonusChanged += OnCivBonusChanged;
        provider.Disposed += OnCivProviderDisposed;
    }

    public void OnCivBonusChanged(CivilizationBonusData change)
    {
        CivilizationBonus.Value += change;
    }

    public void OnCitizenBonusChanged(CitizenBonusData change)
    {
        CitizenBonus.Value += change;
    }

    public void OnCivProviderDisposed(ICivilizationBonusProvider provider)
    {
        CivilizationBonus.Value -= provider.CivBonusData;

        provider.BonusChanged -= OnCivBonusChanged;
        provider.Disposed -= OnCivProviderDisposed;
    }

    public void OnCitizenProviderDisposed(ICitizenBonusProvider provider)
    {
        CitizenBonus.Value -= provider.CitizenBonusData;

        provider.BonusChanged -= OnCitizenBonusChanged;
        provider.Disposed -= OnCitizenProviderDisposed;
    }

    public void Dispose()
    {
        CitizenBonus.OnValueChanged -= OnCitizenDataChanged;
        CivilizationBonus.OnValueChanged -= OnCivilizationDataChanged;
    }

    void OnCitizenDataChanged(CitizenBonusData bonus) => localEvents.General.InvokeCitizenBonusChanged(bonus);
    void OnCivilizationDataChanged(CivilizationBonusData bonus) => localEvents.General.InvokeCivilizationBonusChanged(bonus);
}
