using System;

public class LocalCivilizationEvents
{
    public event Action<BuildingEntity> BuildingDestroyed;
    public void InvokeBuildingDestroyed(BuildingEntity building)
    {
        BuildingDestroyed?.Invoke(building);
    }

    public event Action<ResourceGroup, float> ResourceChanged;
    public void InvokeResourceChanged(ResourceGroup resGroup, float amount)
    {
        ResourceChanged?.Invoke(resGroup, amount);
    }

    public event Action<ResourceGroup, float> ResourceStorageChanged;

    public void InvokeResourceStorageChanged(ResourceGroup resGroup, float amount)
    {
        ResourceStorageChanged?.Invoke(resGroup, amount);
    }

    public event Action<BlueprintEntity> BlueprintCreated;
    public void InvokeBlueprintCreated(BlueprintEntity blueprint)
    {
        BlueprintCreated?.Invoke(blueprint);
    }

    public event Action<ResourceGroup, float> ResourceDeposited;
    public void InvokeResourceDeposited(ResourceGroup res, float amount)
    {
        ResourceChanged?.Invoke(res, amount);
    }
}
