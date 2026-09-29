using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResourceBountyRequest : BountyRequest
{
    public ResourceGroup OfferedType { get; }
    public float OfferedAmount { get; }
    public ResourceGroup RequestedType { get; }

    private readonly List<ResourceBountyBid> bids = new List<ResourceBountyBid>();
    public IReadOnlyList<ResourceBountyBid> Bids => bids;

    public ResourceBountyRequest(byte creatorCivId, ResourceGroup offeredType, float offeredAmount,
        ResourceGroup requestedType, float durationSec)
        : base(creatorCivId, durationSec)
    {
        OfferedType = offeredType;
        OfferedAmount = offeredAmount;
        RequestedType = requestedType;
    }

    public override bool TrySubmitBid(IBountyBid bid)
    {
        if (bid is ResourceBountyBid resourceBid)
        {
            if (resourceBid.BidderCivId == CreatorCivId) return false;
            bids.Add(resourceBid);
            return true;
        }

        Debug.LogError($"[ResourceBountyRequest] IBounty is not ResourceBountyBid: {bid?.GetType().Name}");
        return false;
    }
}
