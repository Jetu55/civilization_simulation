using System.Collections.Generic;
using System;
using UnityEngine;

public class CivilizationDirector : IDisposable
{
    private readonly LocalCivilizationEvents localEvents;
    private readonly ResourceCollectionExecutor resourceCollectionExecutor;
    private readonly ConstructionOrchestrator constructionOrchestrator;
    private readonly List<IMonitor> monitors = new List<IMonitor>();

    public CivilizationDirector(LocalCivilizationEvents localEvents, ResourceCollectionExecutor resourceCollectionExecutor, ConstructionOrchestrator constructionOrchestrator)
    {
        if (localEvents == null) throw new ArgumentNullException(nameof(localEvents));
        if (resourceCollectionExecutor == null) throw new ArgumentNullException(nameof(resourceCollectionExecutor));
        if (constructionOrchestrator == null) throw new ArgumentNullException(nameof(constructionOrchestrator));

        this.localEvents = localEvents;
        this.resourceCollectionExecutor = resourceCollectionExecutor;
        this.constructionOrchestrator = constructionOrchestrator;

        localEvents.Signals.InsufficientResource += OnInsufficientResource;
        localEvents.Signals.StorageCapacityInsufficient += OnResourceStorageCapacityInsufficient;
        localEvents.Signals.ExpanderRequired += OnExpanderRequired;
    }

    public void Dispose()
    {
        localEvents.Signals.InsufficientResource -= OnInsufficientResource;
        localEvents.Signals.StorageCapacityInsufficient -= OnResourceStorageCapacityInsufficient;
        localEvents.Signals.ExpanderRequired -= OnExpanderRequired;
    }

    public void AddMonitor(IMonitor monitor)
    {
        monitors.Add(monitor);
    }

    public void RunMonitors()
    {
        foreach (var monitor in monitors)
        {
            monitor.Monitor();
        }
    }

    private void OnInsufficientResource(ResourceGroup resGroup)
    {
        resourceCollectionExecutor.Execute(resGroup);
    }

    private void OnResourceStorageCapacityInsufficient()
    {
        constructionOrchestrator.TryConstruct(BuildingType.Storage, out ICitizenTask task);
    }

    private void OnExpanderRequired()
    {
        Debug.LogError("sdfsdf");
        constructionOrchestrator.TryConstruct(BuildingType.SettlementBuilding, out ICitizenTask task);
    }
}
