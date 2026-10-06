using System;

public class BountyMonitor : IMonitor
{
    readonly BountyManager bm;
    readonly  LocalCivilizationEvents localEvents;

    public float MonitorRunFrequency => 10;

    public BountyMonitor(BountyManager bm, LocalCivilizationEvents localEvents)
    {
        this.bm = bm ?? throw new ArgumentNullException(nameof(bm));
        this.localEvents = localEvents ?? throw new ArgumentNullException(nameof(localEvents));
    }

    public void Monitor()
    {
        if (bm.BountyBoardService.GlobalBoard.GetLastSeenRequestIndex(bm.LastSeenId) != -1) localEvents.Signals.InvokeNewBountyOnBoard();
    }
}
