using System.Collections.Generic;
using UnityEngine;
using System;

public class BountyBoardService : IBountyResolutionContext
{
    public BountyBoard GlobalBoard { get; } = new();
    readonly Dictionary<byte, Civilization> civDict;
    readonly AutoTimedAction refreshAction;

    public BountyBoardService(Dictionary<byte, Civilization> civDict)
    {
        this.civDict = civDict;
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
                req.Resolve(this);
                GlobalBoard.RemoveRequest(req);
            }
        }
    }

    public Civilization GetCivilization(byte civId)
    {
        if (civDict.TryGetValue(civId, out Civilization value)) return value;
        throw new ArgumentNullException($"[BountyBoardService] Civilization with ID: {civId} not found");
    }
}
