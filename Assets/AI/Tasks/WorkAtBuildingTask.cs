using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class WorkAtBuildingTask : ICitizenTask
{
    public int Priority { get; private set; }
    public bool IsCompleted { get; private set; }
    public event Action<ICitizenTask, TaskResult> TaskEnded;
    public string Name => "WorkAtBuildingTask";

    private BuildingType type;
    private BuildingEntity building;

    private float workTime;
    private float finishTime;

    private IWorkplaceModule module;
    private bool isPathGenerated = false;
    private bool firstStart = true;

    public WorkAtBuildingTask(BuildingType type, BuildingEntity building, int priority, float workTime = 10f)
    {
        this.type = type;
        this.building = building;
        Priority = priority;
        this.workTime = workTime;

        IsCompleted = false;

        if (!building.TryGetModule(type, out module))
        {
            //leszedjük a rajta lévő ilyen modult, ha valamiért nincs akkor ez hibás
            Debug.LogError("Ilyen nem lehetne, nincs rajta a megfelelő modul");
            EndTask(TaskResult.Failure);
        }
    }

    public ICitizenTask CloneTask()
    {
        return new WorkAtBuildingTask(type, building, Priority);
    }

    public void Start(ITaskSubmitter submitter)
    {
        submitter.AddCitizenTask(this);
    }

    public void UpdateTask(CitizenEntity citizen, CitizenTaskContext context)
    {
        //using (PerformanceLogger.Sample("Task.WorkAtBuildingTask"))
        {
            if (IsCompleted) return;
            if (!module.IsActive)
            {
                EndTask(TaskResult.Interrupted);
                return;
            }

            if(building == null || !building.IsValid)
            {
                if(building != null && !building.IsValid)
                {
                    EndTask(TaskResult.Interrupted);
                    return;
                }

                isPathGenerated = false;
            }

            if(!isPathGenerated)
            {
                context.PathFinding.FillPath(citizen.Path, citizen.PathChanged, citizen.WorldPosition, building.InteractPosition);
                isPathGenerated = true;
            }

            if(!citizen.HasReachedTarget)
            {
                citizen.MoveAlongPath(context.GridSystem);
                return;
            }
            else
            {
                if (firstStart) InitFirstStart();
                module.Execute(citizen);
                if (Time.time > finishTime)
                {
                    EndTask(TaskResult.Success);
                    return;
                }
            }
        }
    }

    public void Cancel()
    {
        EndTask(TaskResult.Interrupted);
    }

    private void EndTask(TaskResult result)
    {
        IsCompleted = true;
        building = null;
        TaskEnded?.Invoke(this, result);
    }

    public bool CanBeDoneByCitizen(CitizenEntity citizen)
    {
        return true;
    }

    private void InitFirstStart()
    {
        firstStart = false;
        finishTime = Time.time + workTime;
    }
}
