using System.Collections.Generic;

public interface IStore
{
    public Dictionary<ResourceGroup, float> StoredResources { get; }
    public float CurrentCapacity { get; }
}

public interface IResourceReciever
{
    public float AddResource(ResourceGroup group, float amount);
}

public interface IResourceProvider
{
    public float RemoveResource(ResourceGroup group, float amount);
}

public interface IStoreMerged : IStore, IResourceProvider, IResourceReciever
{
    public float RemainingCarryCapacity { get; }
    public float MaximumCarriedResourceAmount { get; }
}

public interface IStoreSeperated : IStore, IResourceProvider, IResourceReciever
{
    public float MaxCapacityPerResource { get; }
}
