using System;
using System.Collections.Generic;
using UnityEngine;
public class CitizenManager
{
    private List<CitizenEntity> citizens = new List<CitizenEntity>();
    private byte civilizationID;

    private SpatialEntityRegistry entityRegistry;
    private GridSystem gridSystem;
    private IPathFinding pathFinding;
    private float gridSize;
    private GridEvents gridEvents;
    private ITaskProvider taskProvider;

    private PerformanceDebug performanceDebug = new PerformanceDebug(20000);

    private const int MAX_RESOURCE_SEARCH_ITERATIONS = 5;
    private readonly CitizenTaskContext taskContext;

    public CitizenManager(CivilizationContext civContext)
    {
        if(civContext == null) throw new ArgumentNullException(nameof(civContext));

        gridSystem = civContext.GridSystem;
        entityRegistry = civContext.SpatialEntityRegistry;
        gridSize = civContext.GridSystem.GridSize;
        gridEvents = civContext.GridEvents;
        pathFinding = civContext.PathFinding;
        civilizationID = civContext.ID;
        taskProvider = civContext.TaskProvider;

        taskContext = new CitizenTaskContext(gridSystem, entityRegistry, pathFinding, civilizationID, MAX_RESOURCE_SEARCH_ITERATIONS, civContext.TaskSubmitter);
    }

    public IReadOnlyList<CitizenEntity> Citizens => citizens.AsReadOnly();

    public void AddCitizen(CitizenEntity citizen)
    {
        AddNewCitizenToCivilization(citizen);
    }

    public void AddCitizens(List<CitizenEntity> list)
    {
        foreach(CitizenEntity citizen in list)
        {
            AddNewCitizenToCivilization(citizen);
        }
    }

    public void RemoveCitizen(CitizenEntity citizen)
    {
        citizens.Remove(citizen);
    }

    public void RemoveCitizens(List<CitizenEntity> list)
    {
        foreach (CitizenEntity citizen in list)
        {
            citizens.Remove(citizen);
        }
    }

    public void UpdateCitizens()
    {
        foreach(CitizenEntity citizen in citizens)
        {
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
    }

    private void HandleIdleState(CitizenEntity citizen)
    {
        if (citizen.CurrentCapacity > 0)
        {
            //Debug.Log("asdasdasdasdasdasd");
            citizen.CurrentTask = new StoreResourcesTask();
            citizen.State = CitizenState.PerformingTask;
        }
        else
        {
            ICitizenTask nextTask;
            //citizen.CurrentTask = new GatherResourceTask(ResourceGroup.Wood, 0);
            if(taskProvider.TryGetNextCitizenTask(citizen, out nextTask))
            {
                citizen.CurrentTask = nextTask;
                citizen.State = CitizenState.PerformingTask;
            }
        }
    }

    private void HandlePerformingTask(CitizenEntity citizen)
    {
        citizen.CurrentTask.UpdateTask(citizen, taskContext);
        if (citizen.CurrentTask.IsCompleted)
        {
            citizen.CurrentTask = null;
            citizen.State = CitizenState.Idle;
        }
    }

    private void AddNewCitizenToCivilization(CitizenEntity citizen)
    {
        citizen.OwnerID = civilizationID;
        citizen.State = CitizenState.Idle;
        citizens.Add(citizen);
    }
}
