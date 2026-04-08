using System.Collections.Generic;

public interface IBuildingModule : IExecutable
{
    BuildingType BuildingType { get; }
    public string ToString();
    public void OnDestroy();
}

public interface IStorageModule : IBuildingModule
{
    Dictionary<ResourceGroup, float> StoredResources { get; }
    float CurrentCapacity { get; }
    float MaxCapacityPerResource { get; }
    float RemoveResource(ResourceGroup group, float requestedAmount);
}

public interface IHospitalModule : IBuildingModule
{
    float CurrentHealAmount { get; }
}
