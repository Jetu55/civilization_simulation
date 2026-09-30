using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class ResourceTraderExecutor
{
    readonly byte civId;
    readonly ResourceManager rm;
    readonly BountyManager bm;

    public ResourceTraderExecutor(byte civId, ResourceManager rm, BountyManager bm)
    {
        this.civId = civId;
        this.rm = rm ?? throw new ArgumentNullException(nameof(rm));
        this.bm = bm ?? throw new ArgumentNullException(nameof(bm));
    }

    public bool TryPlaceResourceBounty(ResourceGroup resGroup)
    {
        ResourceGroupValuePairStruct res = rm.GetMostResourcePair();

        float amount = rm.GetCurrentMaxStorage(res.Group) * 0.1f;

        float multiplier = (10 - (int)rm.GetStorageLevel(resGroup)) * 1.03f;
        float multiplied = amount * multiplier;

        if (rm.TryReserveResource(res.Group, multiplied))
        {
            bm.BountyBoardService.GlobalBoard.PostRequest(new ResourceBountyRequest(civId, res.Group, multiplied, resGroup, 20));
            return true;
        }

        if (rm.TryReserveResource(res.Group, amount))
        {
            bm.BountyBoardService.GlobalBoard.PostRequest(new ResourceBountyRequest(civId, res.Group, amount, resGroup, 20));
            return true;
        }

        return false;
    }
}
