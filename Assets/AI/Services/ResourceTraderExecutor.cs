using System;

public class ResourceTraderExecutor
{
    readonly byte civId;
    readonly ResourceManager rm;
    readonly BountyManager bm;
    readonly CivilizationHistory ch;

    public ResourceTraderExecutor(byte civId, ResourceManager rm, BountyManager bm, CivilizationHistory ch)
    {
        this.civId = civId;
        this.rm = rm ?? throw new ArgumentNullException(nameof(rm));
        this.bm = bm ?? throw new ArgumentNullException(nameof(bm));
        this.ch = ch ?? throw new ArgumentNullException(nameof(ch));
    }

    public bool TryPlaceResourceBounty(ResourceGroup resGroup)
    {
        ResourceGroupValuePairStruct res = rm.GetMostResourcePair();

        float amount = rm.GetCurrentMaxStorage(res.Group) * 0.1f;

        float multiplier = (10 - (int)rm.GetStorageLevel(resGroup)) * 1.03f;
        float multiplied = amount * multiplier;

        if (multiplied <= 0) return false;

        if (rm.TryReserveResource(res.Group, multiplied))
        {
            bm.BountyBoardService.GlobalBoard.PostRequest(new ResourceBountyRequest(civId, res.Group, multiplied, resGroup, 20));
            ch.CreateResourceTradeHistory();
            return true;
        }

        if (rm.TryReserveResource(res.Group, amount))
        {
            bm.BountyBoardService.GlobalBoard.PostRequest(new ResourceBountyRequest(civId, res.Group, amount, resGroup, 20));
            ch.CreateResourceTradeHistory();
            return true;
        }

        return false;
    }
}
