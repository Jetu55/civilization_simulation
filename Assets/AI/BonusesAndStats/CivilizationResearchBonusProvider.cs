using System;
public class CivilizationResearchBonusProvider : IDisposable, ICivilizationBonusProvider
{
    public event Action<CivilizationBonusData> BonusChanged;
    public event Action<ICivilizationBonusProvider> Disposed;
    private CivilizationBonusData bonus = new CivilizationBonusData(0, 0, 0, 0);
    public CivilizationBonusData CivBonusData => bonus;
    private readonly LocalCivilizationEvents civEvents;

    public CivilizationResearchBonusProvider(LocalCivilizationEvents civEvents)
    {
        this.civEvents = civEvents;

        civEvents.Research.CivilizationBonusResearchCompleted +=
            OnCivilizationBonusResearchCompleted;
    }

    public void Dispose()
    {
        civEvents.Research.CivilizationBonusResearchCompleted -=
            OnCivilizationBonusResearchCompleted;
        Disposed?.Invoke(this);
    }

    private void OnCivilizationBonusResearchCompleted(CivilizationBonusData bonusData)
    {
        bonus += bonusData;
        BonusChanged?.Invoke(bonusData);
    }
}
