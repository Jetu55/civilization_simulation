using System.Collections.Generic;
using UnityEngine;

public class CivilizationCombinedBonus
{
    //private List<ICitizenBonusProvider> citizenBonusProviders = new List<ICitizenBonusProvider>();
    //private List<ICivilizationBonusProvider> civilizationBonusProviders = new List<ICivilizationBonusProvider>();

    private CitizenBonusData citizenChange = CitizenBonusData.Zero;
    private CitizenBonusData citizenBonusData = new CitizenBonusData(1, 1, 1);
    private bool isCitizenDirty = false;
    public CitizenBonusData CitizenBonusData
    {
        get
        {
            if (isCitizenDirty) RecalculateCitizenBonuses();
            return citizenBonusData;
        }
        private set
        {
            citizenBonusData = value;
        }
    }

    private CivilizationBonusData civChange = CivilizationBonusData.Zero;
    private CivilizationBonusData civBonusData = new CivilizationBonusData(1, 1, 1, 1);
    private bool isCivilizationDirty = false;
    public CivilizationBonusData CivBonusData
    {
        get
        {
            if (isCivilizationDirty) RecalculateCivilizationBonuses();
            return civBonusData;
        }
        private set
        {
            civBonusData = value;
        }
    }

    public void AddBonusProvider(ICitizenBonusProvider provider)
    {
        provider.BonusChanged += OnCitizenBonusChanged;
        provider.Disposed += OnCitizenProviderDisposed;
        isCitizenDirty = true;
    }

    public void AddBonusProvider(ICivilizationBonusProvider provider)
    {
        provider.BonusChanged += OnCivBonusChanged;
        provider.Disposed += OnCivProviderDisposed;
        isCivilizationDirty = true;
    }

    public void RecalculateCitizenBonuses()
    {
        citizenBonusData += citizenChange;
        citizenChange = CitizenBonusData.Zero;
        isCitizenDirty = false;
    }

    public void RecalculateCivilizationBonuses()
    {
        civBonusData += civChange;
        civChange = CivilizationBonusData.Zero;
        isCivilizationDirty = false;
    }

    public void OnCivBonusChanged(CivilizationBonusData change)
    {
        civChange += change;
        isCivilizationDirty = true;
    }

    public void OnCitizenBonusChanged(CitizenBonusData change)
    {
        citizenChange += change;
        isCitizenDirty = true;
    }

    public void OnCivProviderDisposed(ICivilizationBonusProvider provider)
    {
        civChange -= provider.CivBonusData;
        provider.BonusChanged -= OnCivBonusChanged;
        provider.Disposed -= OnCivProviderDisposed;
        isCivilizationDirty = true;
    }

    public void OnCitizenProviderDisposed(ICitizenBonusProvider provider)
    {
        citizenChange -= provider.CitizenBonusData;

        provider.BonusChanged -= OnCitizenBonusChanged;
        provider.Disposed -= OnCitizenProviderDisposed;
        isCitizenDirty = true;
    }
}
