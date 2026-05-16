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
        List<(BuildingEntity, BuildingType)> actionNeeded = new List<(BuildingEntity, BuildingType)>();

        foreach(var kvp in wm.Workplaces)
        {
            if(!kvp.Value.IsFull)
            {
                actionNeeded.Add(kvp.Key);
            }
            //int remainingPlaces = kvp.Value.Max - kvp.Value.Current;
            //for (int i = 0; i < remainingPlaces; i++)
            //{
            //    actionNeeded.Add(kvp.Key);
            //}
        }

        foreach((BuildingEntity, BuildingType) key in actionNeeded)
        {
            localEvents.Signals.InvokeWorkerNeededForWorkplace(key);
        }
    }
}
