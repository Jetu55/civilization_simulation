using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class GatherResourceTask : ICitizenTask
{
    public int Priority { get; private set; }
    public bool IsCompleted { get; private set; }
    public event Action<ICitizenTask, TaskResult> OnTaskEnded;
    public string Name => "GatherResourceTask";

    private ResourceGroup targetGroup;
    private ResourceEntity targetResource;
    private bool isPathGenerated = false;

    public GatherResourceTask(ResourceGroup targetGroup, int priority, ResourceEntity resourceEntity = null)
    {
        this.targetGroup = targetGroup;
        targetResource = resourceEntity;
        Priority = priority;
        IsCompleted = false;
    }

    public ICitizenTask CloneTask()
    {
        return new GatherResourceTask(targetGroup, Priority, targetResource);
    }

    public void Start(ITaskSubmitter submitter)
    {
        submitter.AddCitizenTask(this);
    }

    public void UpdateTask(CitizenEntity citizen, CitizenTaskContext context)
    {
        if (IsCompleted) return;

        //ha nincs target vagy már kivágták
        if(targetResource == null || !targetResource.IsValid)
        {
            //ha van target de kivágták
            if(targetResource != null && !targetResource.IsValid)
            {
                EndTask(TaskResult.Success);
                return;
            }

            //ha nincs target keresünk
            if(!context.TaskQueries.TryGetResource(targetGroup, citizen.WorldPosition, context, out targetResource))
            {
                EndTask(TaskResult.Failure);
                return;
            }
            isPathGenerated = false;
        }

        if (!isPathGenerated)
        {
            context.PathFinding.FillPath(citizen.Path, citizen.PathChanged, citizen.WorldPosition, targetResource.InteractPosition);
            isPathGenerated = true;
        }

        if (!citizen.HasReachedTarget)
        {
            citizen.MoveAlongPath();
            return;
        }
        else
        {
            targetResource.Execute(citizen);
            if (citizen.RemainingCarryCapacity <= 0)
            {
                TaskResult result = targetResource.IsValid ? TaskResult.Interrupted : TaskResult.Success;
                EndTask(result);
            }
        }
    }

    public void Cancel()
    {
        IsCompleted = true;
        targetResource = null;
        EndTask(TaskResult.Interrupted);
    }

    public void EndTask(TaskResult result)
    {
        IsCompleted = true;
        OnTaskEnded?.Invoke(this, result);
    }

    public bool CanBeDoneByCitizen(CitizenEntity citizen)
    {
        return true;
    }
}
