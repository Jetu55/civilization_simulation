using System;
public class CivilizationBonuses : IDisposable
{
    public CivBonusData bonus = new CivBonusData();
    private LocalCivilizationEvents civEvents;

    public CivilizationBonuses(LocalCivilizationEvents civEvents)
    {
        if (civEvents == null) throw new ArgumentNullException(nameof(civEvents));
        
        bonus.Init();
        this.civEvents = civEvents;

        civEvents.Research.CivilizationBonusResearchCompleted +=
            OnCivilizationBonusResearchCompleted;
    }

    public void Dispose()
    {
        civEvents.Research.CivilizationBonusResearchCompleted -=
            OnCivilizationBonusResearchCompleted;
    }

    public void OnCivilizationBonusResearchCompleted(CivBonusData bonusData)
    {
        bonus.GatherSpeedMultiplier += bonusData.GatherSpeedMultiplier;
        bonus.ConstructionSpeedMultiplier += bonusData.ConstructionSpeedMultiplier;
        bonus.BonusCarryCapacityMultiplier += bonusData.BonusCarryCapacityMultiplier;
    }
}

public class CivBonusData
{
    public float GatherSpeedMultiplier;
    public float ConstructionSpeedMultiplier;
    public float BonusCarryCapacityMultiplier;

    public CivBonusData()
    {
        GatherSpeedMultiplier = 0.0f;
        ConstructionSpeedMultiplier = 0.0f;
        BonusCarryCapacityMultiplier = 0.0f;
    }

    public void Init()
    {
        GatherSpeedMultiplier = 1.0f;
        ConstructionSpeedMultiplier = 1.0f;
        BonusCarryCapacityMultiplier = 1.0f;
    }
}
