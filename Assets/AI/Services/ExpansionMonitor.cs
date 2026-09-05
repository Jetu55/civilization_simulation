using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class ExpansionMonitor : IMonitor
{
    private CivilizationStatManager civStats;
    private BuildingManagerQueries bmQueries;
    private LocalCivilizationEvents localEvents;

    public ExpansionMonitor(CivilizationStatManager civStats, BuildingManagerQueries bmQueries, LocalCivilizationEvents localEvents)
    {
        if(civStats == null) throw new ArgumentNullException(nameof(civStats));
        if(bmQueries == null) throw new ArgumentNullException(nameof(bmQueries));
        if(localEvents == null) throw new ArgumentNullException(nameof(localEvents));

        this.civStats = civStats;
        this.bmQueries = bmQueries;
        this.localEvents = localEvents;
    }

    public float MonitorRunFrequency => 30f;

    public void Monitor()
    {
        if(bmQueries.CurrentTerritoryExpanders() < civStats.RequiredExpansion)
        {
            localEvents.Signals.InvokeExpanderRequired();
        }
    }
}
