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


    //Research events
    public ResearchEvents Research { get; } = new ResearchEvents();

    public class ResearchEvents
    {
        public event Action<BuildingDataSO, int> NumberOfMaxBuildingsChanged;
        public void InvokeNumberOfMaxBuildingsChanged(BuildingDataSO buildingData, int amount)
        {
            NumberOfMaxBuildingsChanged?.Invoke(buildingData, amount);
        }


        public event Action<BuildingDataSO> BuildingUnlocked;
        public void InvokeBuildingUnlocked(BuildingDataSO building)
        {
            BuildingUnlocked?.Invoke(building);
        }
    }

    //Civilization Requests and control events
    public RequestsAndControlEvents Requests = new RequestsAndControlEvents();

    public class RequestsAndControlEvents
    {
    }
}
