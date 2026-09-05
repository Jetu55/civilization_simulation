using System.Collections.Generic;

public interface IResourceManager: IResourceReciever, IResourceProvider
{
    StorageLevel GetStorageLevel(ResourceGroup resGroup);
    float GetCurrentResourceNumber(ResourceGroup resGroup);
    float GetCurrentMaxStorage(ResourceGroup resGroup);
    bool HaveEnoughResourcesFor(List<ResourceGroupValuePair> costs);
    bool TryRemoveResources(List<ResourceGroupValuePair> costs);
}
