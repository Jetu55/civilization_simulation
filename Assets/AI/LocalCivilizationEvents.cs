using System;

public class LocalCivilizationEvents
{
    public event Action<BuildingEntity> BuildingDestroyed;
    public void InvokeBuildingDestroyed(BuildingEntity building) => BuildingDestroyed?.Invoke(building);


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


    public GeneralEvents General = new GeneralEvents();
    public class GeneralEvents
    {
        public event Action<CivilizationBonusData> BuildingBonusAdded;
        public void InvokeBuildingBonusAdded(CivilizationBonusData bonus) => BuildingBonusAdded?.Invoke(bonus);


        public event Action<CivilizationBonusData> BuildingBonusRemoved;
        public void InvokeBuildingBonusRemoved(CivilizationBonusData bonus) => BuildingBonusRemoved?.Invoke(bonus);


        public event Action<CivilizationBonusData> CivilizationBonusChanged;
        public void InvokeCivilizationBonusChanged(CivilizationBonusData bonus) => CivilizationBonusChanged?.Invoke(bonus);


        public event Action<CitizenBonusData> CitizenBonusChanged;
        public void InvokeCitizenBonusChanged(CitizenBonusData bonus) => CitizenBonusChanged?.Invoke(bonus);
    }


    public RelationEvents Relation = new RelationEvents();
    public class RelationEvents
    {
        public event Action<Relation> RelationChanged;
        public void InvokeRelationChanged(Relation relation) => RelationChanged?.Invoke(relation);
    }

    //Resource events
    public ResourceEvents Resource = new ResourceEvents();

    public class ResourceEvents
    {
        public event Action<ResourceGroup, float> ResourceChanged;
        public void InvokeResourceChanged(ResourceGroup resGroup, float amount) => ResourceChanged?.Invoke(resGroup, amount);


        public event Action<ResourceGroup, float> ResourceStorageChanged;
        public void InvokeResourceStorageChanged(ResourceGroup resGroup, float amount) => ResourceStorageChanged?.Invoke(resGroup, amount);


        public event Action<ResourceGroup, float> ResourceConsumptionChanged;
        public void InvokeResourceConsumptionChanged(ResourceGroup resGroup, float amount) => ResourceConsumptionChanged?.Invoke(resGroup, amount);


        public event Action<ResourceGroup, float> ResourceProductionChanged;
        public void InvokeResourceProductionChanged(ResourceGroup resGroup, float amount) => ResourceProductionChanged?.Invoke(resGroup, amount);
    }

    //Research events
    public ResearchEvents Research { get; } = new ResearchEvents();

    public class ResearchEvents
    {
        public event Action<BuildingDataSO, int> NumberOfMaxBuildingsChanged;
        public void InvokeNumberOfMaxBuildingsChanged(BuildingDataSO buildingData, int amount) => NumberOfMaxBuildingsChanged?.Invoke(buildingData, amount);


        public event Action<BuildingDataSO> BuildingUnlocked;
        public void InvokeBuildingUnlocked(BuildingDataSO building) => BuildingUnlocked?.Invoke(building);


        public event Action<CivilizationBonusData> CivilizationBonusResearchCompleted;
        public void InvokeCivilizationBonusResearchCompleted(CivilizationBonusData bonus) => CivilizationBonusResearchCompleted?.Invoke(bonus);
        
        
        public event Action<CitizenBonusData> CitizenBonusResearchCompleted;
        public void InvokeCitizenBonusResearchCompleted(CitizenBonusData bonus) => CitizenBonusResearchCompleted?.Invoke(bonus);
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


        public event Action<(BuildingEntity, BuildingType)> WorkerNeededForWorkplace;
        public void InvokeWorkerNeededForWorkplace((BuildingEntity, BuildingType) pair) => WorkerNeededForWorkplace?.Invoke(pair);


        public event Action<ResourceGroup> InsufficientProduction;
        public void InvokeInsufficeintProduction(ResourceGroup resGroup) => InsufficientProduction?.Invoke(resGroup);


        public event Action ResidencyRequired;
        public void InvokeResidencyRequired() => ResidencyRequired?.Invoke();


        public event Action NewBountyOnBoard;
        public void InvokeNewBountyOnBoard() => NewBountyOnBoard?.Invoke();


        public event Action InsufficientCombatants;
        public void InvokeInsufficientCombatants() => InsufficientCombatants?.Invoke();
    }

    //Citizen events
    public CitizenEvents Citizen = new CitizenEvents();
    public class CitizenEvents
    {
        public event Action<CitizenEntity> CitizenAdded;
        public void InvokeCitizenAdded(CitizenEntity citizen) => CitizenAdded?.Invoke(citizen);


        public event Action<CitizenEntity> CitizenRemoved;
        public void InvokeCitizenRemoved(CitizenEntity citizen) => CitizenRemoved?.Invoke(citizen);


        public event Action<CitizenEntity, AttributeStats> CitizenAttributesChanged;
        public void InvokeCitizenAttributesChanged(CitizenEntity citizen, AttributeStats delta) => CitizenAttributesChanged?.Invoke(citizen, delta);
    }


    //Military events
    public MilitaryEvents Military { get; } = new MilitaryEvents();
    public class MilitaryEvents
    {
        public event Action<CitizenEntity, Combatant> CitizenJoinedAsAttackingCombatant;
        public void InvokeCitizenJoinedAsAttackingCombatant(CitizenEntity citizen, Combatant combatant) => CitizenJoinedAsAttackingCombatant?.Invoke(citizen, combatant);


        public event Action<CitizenEntity, Combatant> CitizenRetiredFromAttackingCombatant;
        public void InvokeCitizenRetiredFromAttackingCombatant(CitizenEntity citizen, Combatant combatant) => CitizenRetiredFromAttackingCombatant?.Invoke(citizen, combatant);


        public event Action<CitizenEntity, Combatant> CitizenJoinedAsDefendingCombatant;
        public void InvokeCitizenJoinedAsDefendingCombatant(CitizenEntity citizen, Combatant combatant) => CitizenJoinedAsDefendingCombatant?.Invoke(citizen, combatant);


        public event Action<CitizenEntity, Combatant> CitizenRetiredFromDefendingCombatant;
        public void InvokeCitizenRetiredFromDefendingCombatant(CitizenEntity citizen, Combatant combatant) => CitizenRetiredFromDefendingCombatant?.Invoke(citizen, combatant);


        public event Action<byte> CivilizationStartedWar;
        public void InvokeCivilizationStartedWar(byte civId) => CivilizationStartedWar?.Invoke(civId);


        public event Action<byte> CivilizationMadePeace;
        public void InvokeCivilizationMadePeace(byte civId) => CivilizationMadePeace?.Invoke(civId);


        public event Action<Combatant> EnemyAttackedAFriendly;
        public void InvokeEnemyAttackedAFriendly(Combatant combatant) => EnemyAttackedAFriendly?.Invoke(combatant);
    }
}
