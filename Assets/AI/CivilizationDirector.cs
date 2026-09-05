using System.Collections.Generic;
using System;
using UnityEngine;

public class CivilizationDirector : IDisposable
{
    private readonly LocalCivilizationEvents localEvents;
    private readonly ResourceCollectionExecutor resourceCollectionExecutor;
    private readonly WorkplaceAssignerExecutor workplaceAssignerExecutor;
    private readonly ConstructionOrchestrator constructionOrchestrator;

    private readonly BuildingManager buildingManager;

    //private readonly List<IMonitor> monitors = new List<IMonitor>();
    private readonly List<AutoTimedAction> monitorActions = new List<AutoTimedAction>();

    public CivilizationDirector(BuildingManager buildingManager, LocalCivilizationEvents localEvents, ResourceCollectionExecutor resourceCollectionExecutor,
        ConstructionOrchestrator constructionOrchestrator, WorkplaceAssignerExecutor workplaceAssignerExecutor)
    {
        if (buildingManager == null) throw new ArgumentNullException(nameof(buildingManager));
        if (localEvents == null) throw new ArgumentNullException(nameof(localEvents));
        if (resourceCollectionExecutor == null) throw new ArgumentNullException(nameof(resourceCollectionExecutor));
        if (constructionOrchestrator == null) throw new ArgumentNullException(nameof(constructionOrchestrator));
        if (workplaceAssignerExecutor == null) throw new ArgumentNullException(nameof(workplaceAssignerExecutor));

        this.localEvents = localEvents;
        this.resourceCollectionExecutor = resourceCollectionExecutor;
        this.constructionOrchestrator = constructionOrchestrator;
        this.workplaceAssignerExecutor = workplaceAssignerExecutor;
        this.buildingManager = buildingManager;

        localEvents.Signals.InsufficientResource += OnInsufficientResource;
        localEvents.Signals.StorageCapacityInsufficient += OnResourceStorageCapacityInsufficient;
        localEvents.Signals.ExpanderRequired += OnExpanderRequired;
        localEvents.Signals.WorkerNeededForWorkplace += OnWorkerNeededForWorkplace;
        localEvents.Signals.InsufficientProduction += OnInsufficientProduction;
        localEvents.Signals.ResidencyRequired += OnResidencyRequired;
    }

    public void Dispose()
    {
        localEvents.Signals.InsufficientResource -= OnInsufficientResource;
        localEvents.Signals.StorageCapacityInsufficient -= OnResourceStorageCapacityInsufficient;
        localEvents.Signals.ExpanderRequired -= OnExpanderRequired;
        localEvents.Signals.WorkerNeededForWorkplace -= OnWorkerNeededForWorkplace;
        localEvents.Signals.InsufficientProduction -= OnInsufficientProduction;
        localEvents.Signals.ResidencyRequired += OnResidencyRequired;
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
        // itt kell majd a tradinget hívni
    }

    private void OnResourceStorageCapacityInsufficient()
    {
        constructionOrchestrator.TryConstruct(BuildingType.Storage, out ICitizenTask task);
    }

    private void OnExpanderRequired()
    {
        //Debug.LogError("sdfsdf");
        constructionOrchestrator.TryConstruct(BuildingType.SettlementBuilding, out ICitizenTask task);
    }

    private void OnWorkerNeededForWorkplace((BuildingEntity, BuildingType) pair)
    {
        workplaceAssignerExecutor.CreateWorkplaceTask(pair);
    }

    private void OnInsufficientProduction(ResourceGroup resGroup)
    {
        if(buildingManager.Queries.TryGetResourceGeneratorBuildingForConstruction(resGroup, out BuildingDataSO buildingDataSO))
        {
            constructionOrchestrator.TryConstruct(buildingDataSO, out ICitizenTask task);
        }
        //ide majd a cooldown
    }

    private void OnResidencyRequired()
    {
        constructionOrchestrator.TryConstruct(BuildingType.Residential, out ICitizenTask task);
    }
}
