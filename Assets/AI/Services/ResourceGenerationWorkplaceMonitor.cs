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

    public float MonitorRunFrequency => 5;

    public void Monitor()
    {
        foreach(var stats in rm.GlobalResources)
        {
            float productionValue = stats.Value.Production + stats.Value.ProductionPending;
            float consumptionValue = stats.Value.Consumption + stats.Value.ConsumptionPending;
            if (productionValue <= consumptionValue) localEvents.Signals.InvokeInsufficeintProduction(stats.Key);
        }
    }
}
