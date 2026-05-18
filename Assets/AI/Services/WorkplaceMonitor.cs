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

    public float MonitorRunFrequency => 5f;

    public void Monitor()
    {
        List<(BuildingEntity, BuildingType)> actionNeeded = new List<(BuildingEntity, BuildingType)>();

        foreach(var kvp in wm.Workplaces)
        {
            if(!kvp.Key.Item1.TryGetModule(kvp.Key.Item2, out IWorkplaceModule module))
            {
                Debug.LogError("Ilyen nem lehet, nincs az épületen ilyen module");
                continue;
            }
            int priority = module.GetCurrentWorkplacePriority();
            //Debug.LogWarning($"{kvp.Key.Item1.BuildingData.BuildingName}, priority : {priority}");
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
