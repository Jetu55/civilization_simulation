public struct ResourceBountyPayload : IBountyPayload
{
    public readonly ResourceGroup RequestedResource;
    public readonly ResourceGroup OfferedResource;
    public readonly float OfferedAmount;

    public ResourceBountyPayload(ResourceGroup requestedResource, ResourceGroup offeredResource, float offeredAmount)
    {
        RequestedResource = requestedResource;
        OfferedResource = offeredResource;
        OfferedAmount = offeredAmount;
    }
}
