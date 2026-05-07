using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class WorkplaceMonitor : IMonitor
{
    private readonly WorkplaceManager wm;
    private readonly LocalCivilizationEvents localEvents;

    public WorkplaceMonitor(WorkplaceManager wm, LocalCivilizationEvents localEvents)
    {
        if (wm == null) throw new ArgumentNullException(nameof(wm));
        if (localEvents == null) throw new ArgumentNullException(nameof(localEvents));

        this.wm = wm;
        this.localEvents = localEvents;
    }

    public void Monitor()
    {
        foreach(var kvp in wm.Workplaces)
        {
            if(kvp.Value.Current < kvp.Value.Max)
            {
                localEvents.Signals.InvokeWorkerNeededForWorkplace(kvp.Key);
            }
        }
    }
}
