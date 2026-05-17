using System.Collections.Generic;

public interface IResourceManager: IResourceReciever, IResourceProvider
{
    StorageLevel GetStorageLevel(ResourceGroup resGroup);
    bool HaveEnoughResourcesFor(List<ResourceGroupValuePair> costs);
    bool TryRemoveResources(List<ResourceGroupValuePair> costs);
}
