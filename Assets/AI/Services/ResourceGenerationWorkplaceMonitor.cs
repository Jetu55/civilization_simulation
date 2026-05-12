using System;

public class ResourceGenerationWorkplaceMonitor : IMonitor
{
    public ResourceManager rm;
    public LocalCivilizationEvents localEvents;

    public ResourceGenerationWorkplaceMonitor(ResourceManager rm, LocalCivilizationEvents localEvents)
    {
        if (rm == null) throw new ArgumentNullException(nameof(rm));
        if (localEvents == null) throw new ArgumentNullException(nameof(localEvents));

        this.rm = rm;
        this.localEvents = localEvents;
    }

    public void Monitor()
    {
        foreach(var stats in rm.GlobalResources)
        {
            if (stats.Value.Production <= stats.Value.Consumption) localEvents.Signals.InvokeInsufficeintProduction(stats.Key);
        }
    }
}
