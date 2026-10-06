using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResourceBountyBid : IBountyBid
{
    public byte BidderCivId { get; }
    public float OfferedAmount { get; }

    public ResourceBountyBid(byte bidderCivId, float offeredAmount)
    {
        BidderCivId = bidderCivId;
        OfferedAmount = offeredAmount;
    }
}
