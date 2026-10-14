using System.Collections.Generic;
using System;

public class CivilizationDirector : IDisposable
{
    readonly LocalCivilizationEvents localEvents;
    readonly ResourceCollectionExecutor resourceCollectionExecutor;
    readonly WorkplaceAssignerExecutor workplaceAssignerExecutor;
    readonly BountyBidExecutor bountyBidExecutor;
    readonly ResourceTraderExecutor resourceTraderExecutor;
    readonly ConstructionOrchestrator constructionOrchestrator;
    readonly CombatantAssignerExecutor combatantAssignerExecutor;

    readonly BuildingManager buildingManager;

    readonly List<TimedAction> monitorActions = new List<TimedAction>();

    public CivilizationDirector(BuildingManager buildingManager, LocalCivilizationEvents localEvents, ResourceCollectionExecutor resourceCollectionExecutor,
        ConstructionOrchestrator constructionOrchestrator, WorkplaceAssignerExecutor workplaceAssignerExecutor, BountyBidExecutor bountyBidExecutor,
        ResourceTraderExecutor resourceTraderExecutor, CombatantAssignerExecutor combatantAssignerExecutor
        )
    {
        this.buildingManager = buildingManager ?? throw new ArgumentNullException(nameof(buildingManager));
        this.localEvents = localEvents ?? throw new ArgumentNullException(nameof(localEvents));
        this.resourceCollectionExecutor = resourceCollectionExecutor ?? throw new ArgumentNullException(nameof(resourceCollectionExecutor));
        this.constructionOrchestrator = constructionOrchestrator ?? throw new ArgumentNullException(nameof(constructionOrchestrator));
        this.workplaceAssignerExecutor = workplaceAssignerExecutor ?? throw new ArgumentNullException(nameof(workplaceAssignerExecutor));
        this.bountyBidExecutor = bountyBidExecutor ?? throw new ArgumentNullException(nameof(bountyBidExecutor));
        this.resourceTraderExecutor = resourceTraderExecutor ?? throw new ArgumentNullException(nameof(resourceTraderExecutor));
        this.combatantAssignerExecutor = combatantAssignerExecutor ?? throw new ArgumentNullException(nameof(combatantAssignerExecutor));

        localEvents.Signals.InsufficientResource += OnInsufficientResource;
        localEvents.Signals.StorageCapacityInsufficient += OnResourceStorageCapacityInsufficient;
        localEvents.Signals.ExpanderRequired += OnExpanderRequired;
        localEvents.Signals.WorkerNeededForWorkplace += OnWorkerNeededForWorkplace;
        localEvents.Signals.InsufficientProduction += OnInsufficientProduction;
        localEvents.Signals.ResidencyRequired += OnResidencyRequired;
        localEvents.Signals.NewBountyOnBoard += OnNewBountyOnBoard;
        localEvents.Signals.InsufficientCombatants += OnInsufficientCombatants;
    }

    public void Dispose()
    {
        localEvents.Signals.InsufficientResource -= OnInsufficientResource;
        localEvents.Signals.StorageCapacityInsufficient -= OnResourceStorageCapacityInsufficient;
        localEvents.Signals.ExpanderRequired -= OnExpanderRequired;
        localEvents.Signals.WorkerNeededForWorkplace -= OnWorkerNeededForWorkplace;
        localEvents.Signals.InsufficientProduction -= OnInsufficientProduction;
        localEvents.Signals.ResidencyRequired -= OnResidencyRequired;
        localEvents.Signals.NewBountyOnBoard -= OnNewBountyOnBoard;
        localEvents.Signals.InsufficientCombatants -= OnInsufficientCombatants;
    }

    public void AddMonitor(IMonitor monitor)
    {
        monitorActions.Add(new AutoTimedAction(monitor.Monitor, monitor.MonitorRunFrequency));
    }

    public void RunMonitors()
    {
        foreach (TimedAction action in monitorActions)
        {
            action.Run();
        }
    }

    private void OnInsufficientResource(ResourceGroup resGroup)
    {
        if (resourceCollectionExecutor.TryExecute(resGroup)) return;
        if (resourceTraderExecutor.TryPlaceResourceBounty(resGroup)) return;
    }

    private void OnResourceStorageCapacityInsufficient()
    {
        constructionOrchestrator.TryConstruct(BuildingType.Storage, out ICitizenTask _);
    }

    private void OnExpanderRequired()
    {
        constructionOrchestrator.TryConstruct(BuildingType.SettlementBuilding, out ICitizenTask _);
    }

    private void OnWorkerNeededForWorkplace((BuildingEntity, BuildingType) pair)
    {
        workplaceAssignerExecutor.CreateWorkplaceTask(pair);
    }

    private void OnInsufficientProduction(ResourceGroup resGroup)
    {
        if(buildingManager.Queries.TryGetResourceGeneratorBuildingForConstruction(resGroup, out BuildingDataSO buildingDataSO))
        {
            constructionOrchestrator.TryConstruct(buildingDataSO, out ICitizenTask _);
        }
        //ide majd a cooldown
    }

    private void OnResidencyRequired()
    {
        constructionOrchestrator.TryConstruct(BuildingType.Residential, out ICitizenTask _);
    }

    void OnNewBountyOnBoard() => bountyBidExecutor.HandleBounties();

    void OnInsufficientCombatants() => combatantAssignerExecutor.CreateCombatantTasks();
}
