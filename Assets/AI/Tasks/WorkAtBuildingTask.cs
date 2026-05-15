using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class WorkAtBuildingTask : ICitizenTask
{
    public int Priority { get; private set; }
    public bool IsCompleted { get; private set; }
    public event Action<ICitizenTask, TaskResult> OnTaskEnded;
    public string Name => "WorkAtBuildingTask";

    private BuildingType type;
    private BuildingEntity building;

    private float workTime;
    private float finishTime;

    private IBuildingModule module;
    private bool isPathGenerated = false;
    private bool firstStart = true;

    public WorkAtBuildingTask(BuildingType type, BuildingEntity building, int priority, float workTime = 10f)
    {
        this.type = type;
        this.building = building;
        Priority = priority;
        this.workTime = workTime;

        IsCompleted = false;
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
        if (IsCompleted) return;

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
            citizen.MoveAlongPath();
            return;
        }
        else
        {
            if (firstStart) InitFirstStart();
            module.Execute(citizen);
            if (Time.realtimeSinceStartup > finishTime)
            {
                EndTask(TaskResult.Success);
                return;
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
        OnTaskEnded?.Invoke(this, result);
    }

    public bool CanBeDoneByCitizen(CitizenEntity citizen)
    {
        return true;
    }

    private void InitFirstStart()
    {
        firstStart = false;
        //leszedjük a rajta lévő ilyen modult, ha valamiért nincs akkor ez hibás
        if (!building.TryGetModule(type, out module))
        {
            Debug.LogError("Ilyen nem lehetne, nincs rajta a megfelelő modul");
            EndTask(TaskResult.Failure);
        }
        finishTime = Time.realtimeSinceStartup + workTime;
    }
}
