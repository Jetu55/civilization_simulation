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
            if(!kvp.Key.Item1.TryGetModuleWorkplacePriority(kvp.Key.Item2, out int priority))
            {
                Debug.LogError($"Ilyen nem lehetne, nincs ilyen workplace module a BuildingEntityn\n {kvp.Key.Item1.BuildingData.BuildingName}");
                continue;
            }
            if (!kvp.Value.IsFull && priority > 0)
            {
                actionNeeded.Add(kvp.Key);
            }
        }

        foreach((BuildingEntity, BuildingType) key in actionNeeded)
        {
            localEvents.Signals.InvokeWorkerNeededForWorkplace(key);
        }
    }
}
