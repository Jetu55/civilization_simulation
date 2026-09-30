using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class BountyRequest
{
    public int Id { get; private set; } = -1;
    public byte CreatorCivId { get; }
    public float DurationSec { get; }
    public float ExpiryTimestamp { get; private set; }
    public bool IsResolved { get; protected set; } = false;
    public bool IsPosted => Id != -1;

    protected BountyRequest(byte creatorCivId, float durationSec)
    {
        CreatorCivId = creatorCivId;
        DurationSec = durationSec;
    }

    public void AssignBoardData(int assignedId)
    {
        if (IsPosted) throw new InvalidOperationException($"[BountyRequest] Request was already assigned to board");
        Id = assignedId;
        ExpiryTimestamp = Time.time + DurationSec;
    }

    public abstract void DirectBidSubmission(BountyBidHandler handler);

    public abstract bool TrySubmitBid(IBountyBid bid);

    public abstract void Resolve(IBountyResolutionContext context);
}
