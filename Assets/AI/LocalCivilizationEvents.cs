using System;

public class LocalCivilizationEvents
{
    public event Action<BuildingEntity> BuildingDestroyed;
    public void InvokeBuildingDestroyed(BuildingEntity building) => BuildingDestroyed?.Invoke(building);


    public event Action<ResourceGroup, float> ResourceChanged;
    public void InvokeResourceChanged(ResourceGroup resGroup, float amount) => ResourceChanged?.Invoke(resGroup, amount);


    public event Action<ResourceGroup, float> ResourceStorageChanged;
    public void InvokeResourceStorageChanged(ResourceGroup resGroup, float amount) => ResourceStorageChanged?.Invoke(resGroup, amount);


    /// <summary>
    /// When the Building is finished construction and after it has been placed in the GridSystem
    /// Similar to BlueprintCreated, but has BuildingEntity parameter for easier use
    /// </summary>
    public event Action<BuildingEntity> BuildingCreated;
    public void InvokeBuildingCreated(BuildingEntity building) => BuildingCreated?.Invoke(building);


    /// <summary>
    /// When the Blueprint is completed construction
    /// </summary>
    public event Action<BlueprintEntity> BlueprintCreated;
    public void InvokeBlueprintCreated(BlueprintEntity blueprint) => BlueprintCreated?.Invoke(blueprint);


    /// <summary>
    /// When the blueprint gets placed down
    /// </summary>
    public event Action<BlueprintEntity> BlueprintPlaced;
    public void InvokeBlueprintPlaced(BlueprintEntity blueprint) => BlueprintPlaced?.Invoke(blueprint);


    /// <summary>
    /// When the Blueprint gets destroyed
    /// </summary>
    public event Action<BlueprintEntity> BlueprintDestroyed;
    public void InvokeBlueprintDestroyed(BlueprintEntity blueprint) => BlueprintDestroyed?.Invoke(blueprint);

    //Research events
    public ResearchEvents Research { get; } = new ResearchEvents();

    public class ResearchEvents
    {
        public event Action<BuildingDataSO, int> NumberOfMaxBuildingsChanged;
        public void InvokeNumberOfMaxBuildingsChanged(BuildingDataSO buildingData, int amount) => NumberOfMaxBuildingsChanged?.Invoke(buildingData, amount);


        public event Action<BuildingDataSO> BuildingUnlocked;
        public void InvokeBuildingUnlocked(BuildingDataSO building) => BuildingUnlocked?.Invoke(building);


        public event Action<CivBonusData> CivilizationBonusResearchCompleted;
        public void InvokeCivilizationBonusResearchCompleted(CivBonusData bonus) => CivilizationBonusResearchCompleted?.Invoke(bonus);
    }

    //Internal civilization signals
    public SignalEvents Signals = new SignalEvents();

    public class SignalEvents
    {
        public event Action StorageCapacityInsufficient;
        public void InvokeStorageCapacityInsufficient() => StorageCapacityInsufficient?.Invoke();


        public event Action<ResourceGroup> InsufficientResource;
        public void InvokeInsufficientResource(ResourceGroup resGroup) => InsufficientResource?.Invoke(resGroup);


        public event Action ExpanderRequired;
        public void InvokeExpanderRequired() => ExpanderRequired?.Invoke();


        public event Action<BuildingType> WorkerNeededForWorkplace;
        public void InvokeWorkerNeededForWorkplace(BuildingType type) => WorkerNeededForWorkplace?.Invoke(type); 
    }

    //Citizen events
    public CitizenEvents Citizen = new CitizenEvents();
    public class CitizenEvents
    {
        public event Action<CitizenEntity> CitizenAdded;
        public void InvokeCitizenAdded(CitizenEntity citizen) => CitizenAdded?.Invoke(citizen);


        public event Action<CitizenEntity> CitizenRemoved;
        public void InvokeCitizenRemoved(CitizenEntity citizen) => CitizenRemoved?.Invoke(citizen);
    }
}
