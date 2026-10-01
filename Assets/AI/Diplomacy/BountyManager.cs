using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class BountyManager
{
    public BountyBoardService BountyBoardService { get; }
    public int LastSeenId { get; set; } = -1;

    public BountyManager(BountyBoardService bountyBoardService)
    {
        BountyBoardService = bountyBoardService ?? throw new ArgumentNullException(nameof(bountyBoardService));
    }
}
