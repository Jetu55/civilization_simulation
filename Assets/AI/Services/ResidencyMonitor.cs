using System;
public class ResidencyMonitor : IMonitor
{
    LocalCivilizationEvents localEvents;
    BuildingManagerQueries bmq;
    CivilizationStatManager civStatManager;

    public ResidencyMonitor(LocalCivilizationEvents localEvents, BuildingManagerQueries bmq,
        CivilizationStatManager civStatManager)
    {
        this.localEvents = localEvents ?? throw new ArgumentNullException(nameof(localEvents));
        this.bmq = bmq ?? throw new ArgumentNullException(nameof(bmq));
        this.civStatManager = civStatManager ?? throw new ArgumentNullException(nameof(civStatManager));
    }

    public float MonitorRunFrequency => 10f;

    public void Monitor()
    {
        if(civStatManager.RequiredResidencies > bmq.CurrentBuildingsCountByType(BuildingType.Residential))
        {
            localEvents.Signals.InvokeResidencyRequired();
        }
    }
}
