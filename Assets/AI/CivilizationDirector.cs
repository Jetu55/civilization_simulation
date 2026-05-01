using System.Collections.Generic;
using System;
using UnityEngine;

public class CivilizationDirector : IDisposable
{
    private readonly LocalCivilizationEvents localEvents;
    private readonly ResourceCollectionExecutor resourceCollectionExecutor;
    private readonly List<IMonitor> monitors = new List<IMonitor>();

    public CivilizationDirector(LocalCivilizationEvents localEvents, ResourceCollectionExecutor resourceCollectionExecutor)
    {
        if (localEvents == null) throw new ArgumentNullException(nameof(localEvents));
        if (resourceCollectionExecutor == null) throw new ArgumentNullException(nameof(resourceCollectionExecutor));

        this.localEvents = localEvents;
        this.resourceCollectionExecutor = resourceCollectionExecutor;

        localEvents.Signals.InsufficientResource += OnResourceInsufficient;
    }

    public void Dispose()
    {
        localEvents.Signals.InsufficientResource -= OnResourceInsufficient;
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

    private void OnResourceInsufficient(ResourceGroup resGroup)
    {
        resourceCollectionExecutor.Execute(resGroup);
    }
}
