using System;
using System.Collections.Generic;
using UnityEngine;

public class CivilizationCombinedBonus : IDisposable
{
    public EventProperty<CitizenBonusData> CitizenBonusData { get; private set; }

    public EventProperty<CivilizationBonusData> CivilizationBonusData { get; private set; }

    readonly LocalCivilizationEvents localEvents;

    public CivilizationCombinedBonus(LocalCivilizationEvents localEvents)
    {
        this.localEvents = localEvents;

        CitizenBonusData.OnValueChanged += OnCitizenDataChanged;
        CivilizationBonusData.OnValueChanged += OnCivilizationDataChanged;
    }

    public void AddBonusProvider(ICitizenBonusProvider provider)
    {
        CitizenBonusData.Value += provider.CitizenBonusData;

        provider.BonusChanged += OnCitizenBonusChanged;
        provider.Disposed += OnCitizenProviderDisposed;
    }

    public void AddBonusProvider(ICivilizationBonusProvider provider)
    {
        CivilizationBonusData.Value += provider.CivBonusData;

        provider.BonusChanged += OnCivBonusChanged;
        provider.Disposed += OnCivProviderDisposed;
    }

    public void OnCivBonusChanged(CivilizationBonusData change)
    {
        CivilizationBonusData.Value += change;
    }

    public void OnCitizenBonusChanged(CitizenBonusData change)
    {
        CitizenBonusData.Value += change;
    }

    public void OnCivProviderDisposed(ICivilizationBonusProvider provider)
    {
        CivilizationBonusData.Value -= provider.CivBonusData;

        provider.BonusChanged -= OnCivBonusChanged;
        provider.Disposed -= OnCivProviderDisposed;
    }

    public void OnCitizenProviderDisposed(ICitizenBonusProvider provider)
    {
        CitizenBonusData.Value -= provider.CitizenBonusData;

        provider.BonusChanged -= OnCitizenBonusChanged;
        provider.Disposed -= OnCitizenProviderDisposed;
    }

    public void Dispose()
    {
        CitizenBonusData.OnValueChanged -= OnCitizenDataChanged;
        CivilizationBonusData.OnValueChanged -= OnCivilizationDataChanged;
    }

    void OnCitizenDataChanged(CitizenBonusData bonus) => localEvents.Research.InvokeCitizenBonusChanged(bonus);
    void OnCivilizationDataChanged(CivilizationBonusData bonus) => localEvents.Research.InvokeCivilizationBonusChanged(bonus);
}
