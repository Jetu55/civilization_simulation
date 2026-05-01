using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class ExpansionMonitor : IMonitor
{
    private CivilizationStats civStats;
    private BuildingManager bm;
    private LocalCivilizationEvents localEvents;

    public ExpansionMonitor(CivilizationStats civStats, BuildingManager bm, LocalCivilizationEvents localEvents)
    {
        if(civStats == null) throw new ArgumentNullException(nameof(civStats));
        if(bm == null) throw new ArgumentNullException(nameof(bm));
        if(localEvents == null) throw new ArgumentNullException(nameof(localEvents));

        this.civStats = civStats;
        this.bm = bm;
        this.localEvents = localEvents;
    }
    public void Monitor()
    {
        if(bm.CurrentTerritoryExpanders() < civStats.RequiredExpansion)
        {
            localEvents.Signals.InvokeExpanderRequired();
        }
    }
}
