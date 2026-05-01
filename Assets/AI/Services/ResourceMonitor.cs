using System;
using UnityEngine;

public class ResourceMonitor : IMonitor
{
    private readonly ResourceManager rm;
    private readonly LocalCivilizationEvents localCivilizationEvents;

    public ResourceMonitor(ResourceManager rm, LocalCivilizationEvents localCivilizationEvents)
    {
        if (rm == null) throw new ArgumentNullException(nameof(rm));
        if (localCivilizationEvents == null) throw new ArgumentNullException(nameof(localCivilizationEvents));

        this.rm = rm;
        this.localCivilizationEvents = localCivilizationEvents;
    }

    public void Monitor()
    {
        foreach (var kvp in rm.GlobalResources)
        {
            float max = kvp.Value.Max;
            float emptySpace = EmptySpace(max, kvp.Value.Pending, kvp.Value.Stored);
            if(emptySpace > 0)
            {
                localCivilizationEvents.Signals.InvokeInsufficientResource(kvp.Key);
            }
        }
    }

    private float EmptySpace(float max, float pending, float stored) => max - (pending + stored);
}
