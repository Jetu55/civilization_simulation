using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResourceStorageMonitor : IMonitor
{
    private readonly ResourceManager rm;
    private readonly LocalCivilizationEvents localEvents;
    private readonly CivilizationStats civStats;

    public ResourceStorageMonitor(ResourceManager rm, LocalCivilizationEvents localCivilizationEvents, CivilizationStats civStats)
    {
        if (rm == null) throw new ArgumentNullException(nameof(rm));
        if (localCivilizationEvents == null) throw new ArgumentNullException(nameof(localCivilizationEvents));
        if (civStats == null) throw new ArgumentNullException(nameof(civStats));

        this.rm = rm;
        this.localEvents = localCivilizationEvents;
        this.civStats = civStats;
    }

    public void Monitor()
    {
        foreach (var kvp in rm.GlobalResources)
        {
            if (civStats.RequiredStorageCapacity > kvp.Value.Max + kvp.Value.PendingMax)
                localEvents.Signals.InvokeStorageCapacityInsufficient();
        }

    }
}
