using System;
using UnityEngine;

public abstract class BountyRequest
{
    public int Id { get; private set; } = -1;
    public byte CreatorCivId { get; }
    public float DurationSec { get; }
    public float ExpiryTimestamp { get; private set; }
    public bool IsPosted => Id != -1;

    protected BountyRequest(byte creatorCivId, float durationSec)
    {
        CreatorCivId = creatorCivId;
        DurationSec = durationSec;
    }

    public abstract bool TrySubmitBid(IBountyBid bid);

    public void AssignBoardData(int assignedId)
    {
        if (IsPosted) throw new InvalidOperationException($"[BountyRequest] Request was already assigned to board");
        Id = assignedId;
        ExpiryTimestamp = Time.time + DurationSec;
    }
}
