using System.Collections.Generic;
using System;
using UnityEngine;

public class CivilizationDirector : IDisposable
{
    private readonly LocalCivilizationEvents localEvents;
    private readonly ResourceCollectionExecutor resourceCollectionExecutor;
    private readonly WorkplaceAssignerExecutor workplaceAssignerExecutor;
    private readonly ConstructionOrchestrator constructionOrchestrator;
    //private readonly List<IMonitor> monitors = new List<IMonitor>();
    private readonly List<TimedAction> monitorActions = new List<TimedAction>();

    public CivilizationDirector(LocalCivilizationEvents localEvents, ResourceCollectionExecutor resourceCollectionExecutor,
        ConstructionOrchestrator constructionOrchestrator, WorkplaceAssignerExecutor workplaceAssignerExecutor)
    {
        if (localEvents == null) throw new ArgumentNullException(nameof(localEvents));
        if (resourceCollectionExecutor == null) throw new ArgumentNullException(nameof(resourceCollectionExecutor));
        if (constructionOrchestrator == null) throw new ArgumentNullException(nameof(constructionOrchestrator));
        if (workplaceAssignerExecutor == null) throw new ArgumentNullException(nameof(workplaceAssignerExecutor));

        this.localEvents = localEvents;
        this.resourceCollectionExecutor = resourceCollectionExecutor;
        this.constructionOrchestrator = constructionOrchestrator;
        this.workplaceAssignerExecutor = workplaceAssignerExecutor;

        localEvents.Signals.InsufficientResource += OnInsufficientResource;
        localEvents.Signals.StorageCapacityInsufficient += OnResourceStorageCapacityInsufficient;
        localEvents.Signals.ExpanderRequired += OnExpanderRequired;
        localEvents.Signals.WorkerNeededForWorkplace += OnWorkerNeededForWorkplace;
    }

    public void Dispose()
    {
        localEvents.Signals.InsufficientResource -= OnInsufficientResource;
        localEvents.Signals.StorageCapacityInsufficient -= OnResourceStorageCapacityInsufficient;
        localEvents.Signals.ExpanderRequired -= OnExpanderRequired;
        localEvents.Signals.WorkerNeededForWorkplace -= OnWorkerNeededForWorkplace;
    }

    public void AddMonitor(IMonitor monitor)
    {
        //monitors.Add(monitor);
        monitorActions.Add(new TimedAction(monitor.Monitor, 5f));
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

    private void OnWorkerNeededForWorkplace(BuildingType type)
    {
        workplaceAssignerExecutor.CreateWorkplaceTask(type);
    }
}
