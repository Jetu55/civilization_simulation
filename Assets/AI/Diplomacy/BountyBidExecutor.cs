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
        for(int i = index; i < bountyManager.BountyBoardService.GlobalBoard.Requests.Count; i++)
        {
            bountyManager.BountyBoardService.GlobalBoard.Requests[i].DirectBidSubmission(bountyBidHandler);
        }
    }
}
