using System.Collections.Generic;

public interface IBuildingModule : IExecutableEntity, IUIDisplay
{
    BuildingType BuildingType { get; }
    public string ToString();
    public void OnDestroy();
}

public interface IResourceUsageModule : IBuildingModule
{
    void PayUsageCost();
}

public interface IWorkplaceModule : IResourceUsageModule
{
    bool IsActive { get; }
    bool IsReadyForWorker();
    int GetCurrentWorkplacePriority();
}

public interface IStorageModule : IBuildingModule, IResourceProvider, IResourceReciever
{
}

public interface IResourceGeneratorModule : IWorkplaceModule
{
}

public interface IHospitalModule : IResourceUsageModule
{
    float CurrentHealAmount { get; }
}
