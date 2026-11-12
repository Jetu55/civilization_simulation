using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

using Random = UnityEngine.Random;

public class BountyBidHandler
{
    readonly byte civId;
    readonly ResourceManager resourceManager;
    readonly RelationManager relationManager;

    public BountyBidHandler(byte civId, ResourceManager resourceManager, RelationManager relationManager)
    {
        this.civId = civId;
        this.resourceManager = resourceManager ?? throw new ArgumentNullException(nameof(resourceManager));
        this.relationManager = relationManager ?? throw new ArgumentNullException(nameof(relationManager));
    }

    public void HandleResourceBountyBid(ResourceBountyRequest request)
    {
        if (request.CreatorCivId == civId) return;
        if (!relationManager.TryGetRelationStatus(request.CreatorCivId, out RelationStatus relationStatus)) return;
        if (relationStatus == RelationStatus.Enemy) return;

        StorageLevel requestedResourceLevel = resourceManager.GetStorageLevel(request.RequestedType);
        StorageLevel offeredResourceLevel = resourceManager.GetStorageLevel(request.OfferedType);

        if (requestedResourceLevel >= StorageLevel.LT50 &&
            offeredResourceLevel <= StorageLevel.LT60)
        {
            float multiplier = Random.Range(0.95f, 1.05f);
            multiplier += (int)requestedResourceLevel * 0.02f;
            multiplier += (10 - (int)offeredResourceLevel) * 0.04f;
            if (relationStatus >= RelationStatus.Good) multiplier += (int)relationStatus * 0.02f;

            float amount = request.OfferedAmount * multiplier * 0.7f;

            if(resourceManager.TryReserveResource(request.RequestedType, amount)) request.TrySubmitBid(new ResourceBountyBid(civId, amount));
        }
    }
}
