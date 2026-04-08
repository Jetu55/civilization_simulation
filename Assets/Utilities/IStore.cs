using System.Collections.Generic;

public interface IStore
{
    public Dictionary<ResourceGroup, float> StoredResources { get; }
    public float CurrentCapacity { get; }
    public float AddResource(ResourceGroup group, float amount);
    public float RemoveResource(ResourceGroup group, float amount);
}

public interface IStoreMerged : IStore
{
    public float RemainingCarryCapacity { get; }
    public float MaximumCarriedResourceAmount { get; }
}

public interface IStoreSeperated : IStore
{
    public float MaxCapacityPerResource { get; }
}
