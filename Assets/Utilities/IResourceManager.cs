public interface IResourceManager: IResourceReciever, IResourceProvider
{
    StorageLevel GetStorageLevel(ResourceGroup resGroup);
}
