using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class BountyBidExecutor
{
    readonly BountyBidHandler bountyBidHandler;
    readonly BountyManager bountyManager;

    public BountyBidExecutor(BountyBidHandler bountyBidHandler, BountyManager bountyManager)
    {
        this.bountyBidHandler = bountyBidHandler ?? throw new ArgumentNullException(nameof(bountyBidHandler));
        this.bountyManager = bountyManager ?? throw new ArgumentNullException(nameof(bountyManager));
    }

    public void HandleBounties()
    {
        int index = bountyManager.BountyBoardService.GlobalBoard.GetLastSeenRequestIndex(bountyManager.LastSeenId);
        if (index < 0) return;

        IReadOnlyList<BountyRequest> requests = bountyManager.BountyBoardService.GlobalBoard.Requests;
        if (requests.Count == 0) return;

        for(; index < requests.Count; index++)
        {
            requests[index].DirectBidSubmission(bountyBidHandler);
        }

        bountyManager.LastSeenId = requests[requests.Count-1].Id;
    }
}
