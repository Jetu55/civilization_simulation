using System;
using System.Collections.Generic;
using UnityEngine;
public class CitizenManager : IDisposable
{
    private List<CitizenEntity> citizens;
    private List<CitizenEntity> citizensToRemove = new List<CitizenEntity>();
    private LocalCivilizationEvents localEvents;
    private ITaskProvider taskProvider;

    private readonly CitizenTaskContext taskContext;

    public CitizenManager(CivilizationContext civContext, List<CitizenEntity> citizens,
        CitizenTaskContext taskContext)
    {
        if (civContext == null) throw new ArgumentNullException(nameof(civContext));
        this.citizens = citizens ?? throw new ArgumentNullException(nameof(citizens));
        this.taskContext = taskContext ?? throw new ArgumentNullException(nameof(taskContext));

        taskProvider = civContext.TaskProvider;

        localEvents = civContext.LocalCivilizationEvents;
        
        localEvents.Citizen.CitizenAdded += OnCitizenAdded;
        localEvents.Citizen.CitizenRemoved += OnCitizenRemoved;
    }

    public void Dispose()
    {
        localEvents.Citizen.CitizenAdded -= OnCitizenAdded;
        localEvents.Citizen.CitizenRemoved -= OnCitizenRemoved;
        foreach(CitizenEntity citizen in citizens)
        {
            citizen.Dispose();
        }
        citizens.Clear();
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
        foreach (CitizenEntity citizen in citizens)
        {
            citizen.UpdateCitizen(taskContext);

            //using (PerformanceLogger.Sample("CitizenManager.HandleIdleState"))
            {
                if (citizen.State == CitizenState.Idle)
                {
                    HandleIdleState(citizen);
                }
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
        if (taskProvider.TryGetNextCitizenTask(citizen, out ICitizenTask nextTask))
        {
            citizen.SetTask(nextTask);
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
