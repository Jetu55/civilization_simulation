using System;
using System.Collections.Generic;
using UnityEngine;
public class CitizenManager : IDisposable
{
    private List<CitizenEntity> citizens;
    private List<CitizenEntity> citizensToRemove = new List<CitizenEntity>();
    private byte civilizationID;

    private SpatialEntityRegistry entityRegistry;
    private GridSystem gridSystem;
    private IPathFinding pathFinding;
    private ITaskProvider taskProvider;
    private LocalCivilizationEvents localCivilizationEvents;

    private PerformanceDebug performanceDebug = new PerformanceDebug(20000);

    private const int MAX_RESOURCE_SEARCH_ITERATIONS = 2;
    private readonly CitizenTaskContext taskContext;

    public CitizenManager(CivilizationContext civContext, List<CitizenEntity> citizens)
    {
        if(civContext == null) throw new ArgumentNullException(nameof(civContext));
        if (citizens == null) throw new ArgumentNullException(nameof(citizens));

        gridSystem = civContext.GridSystem;
        entityRegistry = civContext.SpatialEntityRegistry;
        pathFinding = civContext.PathFinding;
        civilizationID = civContext.ID;
        taskProvider = civContext.TaskProvider;
        localCivilizationEvents = civContext.LocalCivilizationEvents;
        this.citizens = citizens;


        TaskQueries _taskQueries = new TaskQueries();

        taskContext = new CitizenTaskContext(gridSystem, entityRegistry, pathFinding, civilizationID, MAX_RESOURCE_SEARCH_ITERATIONS, civContext.TaskSubmitter, _taskQueries);
        
        localCivilizationEvents.Citizen.CitizenAdded += OnCitizenAdded;
        localCivilizationEvents.Citizen.CitizenRemoved += OnCitizenRemoved;
    }

    public void Dispose()
    {
        localCivilizationEvents.Citizen.CitizenAdded -= OnCitizenAdded;
        localCivilizationEvents.Citizen.CitizenRemoved -= OnCitizenRemoved;
    }

    public IReadOnlyList<CitizenEntity> Citizens => citizens.AsReadOnly();

    public void OnCitizenAdded(CitizenEntity citizen)
    {
        AddNewCitizenToCivilization(citizen);
    }

    public void OnCitizenRemoved(CitizenEntity citizen)
    {
        citizensToRemove.Add(citizen);
    }

    public void UpdateCitizens()
    {
        foreach(CitizenEntity citizen in citizens)
        {
            citizen.UpdateCitizen(taskContext);
            switch (citizen.State)
            {
                case CitizenState.Idle:
                    HandleIdleState(citizen);
                    break;
                case CitizenState.PerformingTask:
                    HandlePerformingTask(citizen);
                    break;
            }
        }
        RemoveCitizens();
    }

    private void RemoveCitizens()
    {
        for (int i = 0; i < citizensToRemove.Count; i++)
        {
            citizens.Remove(citizensToRemove[i]);
        }
        citizensToRemove.Clear();
    }

    private void HandleIdleState(CitizenEntity citizen)
    {
        //Ez sem kell már
        if (citizen.CurrentCapacity > 0)
        {
            citizen.CurrentTask = new StoreResourcesTask();
            citizen.State = CitizenState.PerformingTask;
        }
        else
        {
            ICitizenTask nextTask;
            if(taskProvider.TryGetNextCitizenTask(citizen, out nextTask))
            {
                citizen.CurrentTask = nextTask;
                citizen.State = CitizenState.PerformingTask;
            }
        }
    }

    private void HandlePerformingTask(CitizenEntity citizen)
    {
        
    }

    private void AddNewCitizenToCivilization(CitizenEntity citizen)
    {
        citizens.Add(citizen);
    }
}
