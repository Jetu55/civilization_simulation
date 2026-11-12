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
    public float MaxStorage { get; }
}

public interface IResourceGeneratorModule : IWorkplaceModule
{
    public float NeededWork { get; }
    public float CurrentWork { get; }
    public float ProductionScale { get; }
    public IReadOnlyList<ResourceGroupValuePair> ResourceYields { get; }
    public List<ResourceGroupValuePair> UsageCosts { get; }
}

public interface IResidentialBuildngModule : IBuildingModule
{
    public float CitizenSpawnRateBonus { get; }
}

public interface IHospitalModule : IResourceUsageModule
{
    float CurrentHealAmount { get; }
}
