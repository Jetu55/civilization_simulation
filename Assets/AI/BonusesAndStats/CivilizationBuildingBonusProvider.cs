using System;
using UnityEngine;

public class CivilizationBuildingBonusProvider : IDisposable, ICivilizationBonusProvider
{
    private readonly LocalCivilizationEvents civEvents;

    private CivilizationBonusData bonus = new CivilizationBonusData(0, 0, 0, 0);
    public CivilizationBonusData CivBonusData => bonus;

    public event Action<CivilizationBonusData> BonusChanged;
    public event Action<ICivilizationBonusProvider> Disposed;

    public CivilizationBuildingBonusProvider(LocalCivilizationEvents civEvents)
    {
        this.civEvents = civEvents ?? throw new ArgumentNullException(nameof(civEvents));

        civEvents.General.BuildingBonusAdded +=
            OnBuildingBonusAdded;
        civEvents.General.BuildingBonusRemoved +=
            OnBuildingBonusRemoved;
    }

    private void OnBuildingBonusRemoved(CivilizationBonusData data)
    {
        bonus -= data;
        BonusChanged?.Invoke(data);
    }

    private void OnBuildingBonusAdded(CivilizationBonusData data)
    {
        bonus += data;
        BonusChanged?.Invoke(data);
    }

    public void Dispose()
    {
        civEvents.General.BuildingBonusAdded -=
            OnBuildingBonusAdded;
        civEvents.General.BuildingBonusRemoved -=
            OnBuildingBonusRemoved;
        Disposed?.Invoke(this);
    }
}
