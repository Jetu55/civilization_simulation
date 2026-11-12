using System.Collections.Generic;
using UnityEngine;
using System;

public class BountyBoardService
{
    public BountyBoard GlobalBoard { get; } = new();
    readonly AutoTimedAction refreshAction;
    ICivilizationIdentifier civilizationIdentifier;

    public BountyBoardService(ICivilizationIdentifier civilizationIdentifier)
    {
        this.civilizationIdentifier = civilizationIdentifier;
        refreshAction = new AutoTimedAction(UpdateBoard, 1f);
    }

    public void Run() => refreshAction.Run();

    void UpdateBoard()
    {
        float now = Time.time;
        var active = GlobalBoard.Requests;

        for (int i = active.Count - 1; i >= 0; i--)
        {
            BountyRequest req = active[i];
            if (now >= req.ExpiryTimestamp && !req.IsResolved)
            {
                req.Resolve(civilizationIdentifier);
                GlobalBoard.RemoveRequest(req);
            }
        }
    }
}
