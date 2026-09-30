using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResourceBountyRequest : BountyRequest
{
    public ResourceGroup OfferedType { get; }
    public float OfferedAmount { get; }
    public ResourceGroup RequestedType { get; }

    readonly List<ResourceBountyBid> bids = new List<ResourceBountyBid>();
    public IReadOnlyList<ResourceBountyBid> Bids => bids;

    List<ResourceBountyBid> rejectedBids;

    public ResourceBountyRequest(byte creatorCivId, ResourceGroup offeredType, float offeredAmount,
        ResourceGroup requestedType, float durationSec)
        : base(creatorCivId, durationSec)
    {
        OfferedType = offeredType;
        OfferedAmount = offeredAmount;
        RequestedType = requestedType;
    }

    public override void DirectBidSubmission(BountyBidHandler handler)
    {
        handler.HandleResourceBountyBid(this);
    }

    public override bool TrySubmitBid(IBountyBid bid)
    {
        if (bid is ResourceBountyBid resourceBid)
        {
            if (resourceBid.BidderCivId == CreatorCivId) return false;
            bids.Add(resourceBid);
            return true;
        }

        Debug.LogError($"[ResourceBountyRequest] IBountyBid is not ResourceBountyBid: {bid?.GetType().Name}");
        return false;
    }

    public override void Resolve(IBountyResolutionContext context)
    {
        if (IsResolved) return;
        IsResolved = true;

        Civilization creator = context.GetCivilization(CreatorCivId);
        if (creator == null) return;

        HandleBids(creator, context);
    }

    void HandleRejectedBids(IBountyResolutionContext context)
    {
        foreach (ResourceBountyBid bid in rejectedBids)
        {
            Civilization bidder = context.GetCivilization(bid.BidderCivId);
            bidder.ResourceManager.ReleaseReservedResource(RequestedType, bid.OfferedAmount);

            bidder.RelationManager.TryAddRelationValue(CreatorCivId, -20);
        }
    }

    void HandleAcceptedBid(ResourceBountyBid acceptedBid, Civilization creator, IBountyResolutionContext context)
    {
        creator.ResourceManager.ConsumeReservedResource(OfferedType, OfferedAmount);

        Civilization bidder = context.GetCivilization(acceptedBid.BidderCivId);
        bidder.ResourceManager.ConsumeReservedResource(RequestedType, acceptedBid.OfferedAmount);

        creator.RelationManager.TryAddRelationValue(acceptedBid.BidderCivId, 50);
        bidder.RelationManager.TryAddRelationValue(CreatorCivId, 50);
    }

    bool HandleAdditionalAcceptedBid(ResourceBountyBid acceptedBid, Civilization creator, IBountyResolutionContext context)
    {
        if(creator.ResourceManager.TryRemoveResource(OfferedType, OfferedAmount))
        {
            Civilization bidder = context.GetCivilization(acceptedBid.BidderCivId);
            bidder.ResourceManager.ConsumeReservedResource(RequestedType, acceptedBid.OfferedAmount);

            creator.RelationManager.TryAddRelationValue(acceptedBid.BidderCivId, 50);
            bidder.RelationManager.TryAddRelationValue(CreatorCivId, 50);

            return true;
        }
        return false;
    }

    void AllBidsRejected(Civilization creator)
    {
        creator.ResourceManager.ReleaseReservedResource(OfferedType, OfferedAmount);
    }

    void HandleBids(Civilization creator, IBountyResolutionContext context)
    {
        List<BidValue> bidValues = EvaluateBids(creator);
        if (bidValues.Count == 0)
        {
            AllBidsRejected(creator);
            HandleRejectedBids(context);
            return;
        }

        HandleAcceptedBid(bidValues[0].Bid, creator, context);

        int index;
        for(index = 1; index < bidValues.Count; index++)
        {
            if (creator.ResourceManager.GetStorageLevel(OfferedType) < StorageLevel.LT70) break;
            if (!HandleAdditionalAcceptedBid(bidValues[index].Bid, creator, context))
            {
                rejectedBids.Add(bidValues[index].Bid);
            }
        }
    }

    List<BidValue> EvaluateBids(Civilization creator)
    {
        List<BidValue> bidList = new();
        foreach (ResourceBountyBid bid in bids)
        {
            RelationStatus relation = creator.RelationManager.GetRelationStatus(bid.BidderCivId);
            if (relation == RelationStatus.Enemy)
            {
                if (rejectedBids == null) rejectedBids = new();
                rejectedBids.Add(bid);
                continue;
            }
            float value = bid.OfferedAmount;
            value *= (int)relation * 1.05f;

            bool success = false;
            BidValue bidValue = new BidValue(bid, value);
            for (int i = 0; i < bidList.Count; i++)
            {
                if (bidList[i].Value < value)
                {
                    bidList.Insert(i, bidValue);
                    success = true;
                    break;
                }
            }
            if (!success) bidList.Add(bidValue);
        }
        return bidList;
    }

    private readonly struct BidValue
    {
        public readonly ResourceBountyBid Bid;
        public readonly float Value;
        public BidValue(ResourceBountyBid bid, float value)
        {
            Bid = bid;
            Value = value;
        }
    }
}
