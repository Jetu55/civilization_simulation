using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingHP : IDisposable
{
    public Health Health { get; private set; }
    LocalCivilizationEvents localEvents;

    const string CIV_MAXHP_BONUS_NAME = "CivBuildingHpMultiplier";

    public BuildingHP(float maxHP, BuildingContext context)
    {
        localEvents = context.LocalEvents;
        localEvents.General.CivilizationBonusChanged += OnBuildingHPBonusChanged;

        Health = new Health(maxHP);
        ApplyMaxHealth(context.CombinedBonus.CivilizationBonus.Value);
    }

    void OnBuildingHPBonusChanged(CivilizationBonusData bonus) => ApplyMaxHealth(bonus);

    void ApplyMaxHealth(CivilizationBonusData bonus) => Health.MaxHealthStat.SetMultiplier(CIV_MAXHP_BONUS_NAME, bonus.BuildingHPMultiplier);

    public void AddHP(float hp) => Health.AddHealth(hp);

    /// <summary>
    /// Damages the building, and returns wether the building died
    /// </summary>
    /// <param name="dmg">DMG the building takes</param>
    /// <returns>True if it died, false if it didnt</returns>
    public bool TakeDamage(float dmg)
    {
        Health.TakeDamage(dmg);
        return Health.HP <= 0;
    }

    public void Dispose()
    {
        localEvents.General.CivilizationBonusChanged -= OnBuildingHPBonusChanged;
        Health.Dispose();
    }
}
