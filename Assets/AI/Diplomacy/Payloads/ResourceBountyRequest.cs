using System.Collections.Generic;
using UnityEngine;

public class ResourceBountyRequest : BountyRequest
{
    public ResourceGroup OfferedType { get; }
    public float OfferedAmount { get; }
    public ResourceGroup RequestedType { get; }

    readonly List<ResourceBountyBid> bids = new List<ResourceBountyBid>();
    public IReadOnlyList<ResourceBountyBid> Bids => bids;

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
            if (resourceBid.OfferedAmount <= 0)
            {
                Debug.LogWarning("[ResourceBountyRequest] OfferedAmount is <= 0");
                return false;
            }
            bids.Add(resourceBid);
            return true;
        }

        Debug.LogError($"[ResourceBountyRequest] IBountyBid is not ResourceBountyBid: {bid?.GetType().Name}");
        return false;
    }

    public override void Resolve(ICivilizationIdentifier context)
    {
        if (IsResolved) return;
        IsResolved = true;

        Civilization creator = context.GetCivilization(CreatorCivId);
        if (creator == null) return;

        HandleBids(creator, context);
    }

    void HandleRejectedBid(ResourceBountyBid bid, ICivilizationIdentifier context)
    {
        Civilization bidder = context.GetCivilization(bid.BidderCivId);
        bidder.ResourceManager.ReleaseReservedResource(RequestedType, bid.OfferedAmount);

        bidder.RelationManager.TryAddRelationValue(CreatorCivId, -20);
    }

    void HandleInitialAcceptedBid(ResourceBountyBid acceptedBid, Civilization creator, ICivilizationIdentifier context)
    {
        creator.ResourceManager.ConsumeReservedResource(OfferedType, OfferedAmount);

        AcceptBid(acceptedBid, creator, context);
    }

    bool HandleAdditionalAcceptedBid(ResourceBountyBid acceptedBid, Civilization creator, ICivilizationIdentifier context)
    {
        if (creator.ResourceManager.GetStorageLevel(OfferedType) >= StorageLevel.LT70 &&
            creator.ResourceManager.TryRemoveResource(OfferedType, OfferedAmount))
        {
            AcceptBid(acceptedBid, creator, context);

            return true;
        }
        return false;
    }

    void AcceptBid(ResourceBountyBid acceptedBid, Civilization creator, ICivilizationIdentifier context)
    {
        Civilization bidder = context.GetCivilization(acceptedBid.BidderCivId);
        bidder.ResourceManager.ConsumeReservedResource(RequestedType, acceptedBid.OfferedAmount);

        creator.ResourceManager.AddResource(RequestedType, acceptedBid.OfferedAmount);
        bidder.ResourceManager.AddResource(OfferedType, OfferedAmount);

        creator.RelationManager.TryAddRelationValue(acceptedBid.BidderCivId, 50);
        bidder.RelationManager.TryAddRelationValue(CreatorCivId, 50);
    }

    void HandleBids(Civilization creator, ICivilizationIdentifier context)
    {
        if (Bids.Count == 0)
        {
            creator.ResourceManager.ReleaseReservedResource(OfferedType, OfferedAmount);
            return;
        }

        List<BidValue> bidValues = EvaluateBids(creator, context);

        if (bidValues.Count == 0)
        {
            creator.ResourceManager.ReleaseReservedResource(OfferedType, OfferedAmount);
            return;
        }

        HandleInitialAcceptedBid(bidValues[0].Bid, creator, context);

        for(int index = 1; index < bidValues.Count; index++)
        {
            if (!HandleAdditionalAcceptedBid(bidValues[index].Bid, creator, context))
            {
                HandleRejectedBid(bidValues[index].Bid, context);
            }
        }
    }

    List<BidValue> EvaluateBids(Civilization creator, ICivilizationIdentifier context)
    {
        List<BidValue> bidList = new();
        foreach (ResourceBountyBid bid in bids)
        {
            //Civ does not exist anymore
            if (!creator.RelationManager.TryGetRelationStatus(bid.BidderCivId, out RelationStatus relation)) continue;

            if (relation == RelationStatus.Hostile)
            {
                HandleRejectedBid(bid, context);
                continue;
            }

            float value = bid.OfferedAmount;
            value *= (int)relation * 1.05f;
            bool success = false; //if false, it will be placed at the back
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
