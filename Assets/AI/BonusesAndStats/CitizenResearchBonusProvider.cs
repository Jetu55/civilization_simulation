using System;
public class CitizenResearchBonusProvider : IDisposable, ICitizenBonusProvider
{
    public event Action<CitizenBonusData> BonusChanged;
    public event Action<ICitizenBonusProvider> Disposed;
    private CitizenBonusData bonus = new CitizenBonusData(0, 0, 0);
    public CitizenBonusData CitizenBonusData => bonus;
    private LocalCivilizationEvents civEvents;

    public CitizenResearchBonusProvider(LocalCivilizationEvents civEvents)
    {
        if (civEvents == null) throw new ArgumentNullException(nameof(civEvents));
        
        this.civEvents = civEvents;

        civEvents.Research.CitizenBonusResearchCompleted +=
            OnCitizenBonusResearchCompleted;
    }

    public void Dispose()
    {
        civEvents.Research.CitizenBonusResearchCompleted -=
            OnCitizenBonusResearchCompleted;
        Disposed?.Invoke(this);
    }

    private void OnCitizenBonusResearchCompleted(CitizenBonusData bonusData)
    {
        bonus = new CitizenBonusData
        (
            bonus.GatherSpeedMultiplier + bonusData.GatherSpeedMultiplier,
            bonus.ConstructionSpeedMultiplier + bonusData.ConstructionSpeedMultiplier,
            bonus.CarryCapacityMultiplier + bonusData.CarryCapacityMultiplier
        );
        BonusChanged?.Invoke(bonusData);
    }
}
