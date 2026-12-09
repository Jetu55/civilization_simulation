using System;
using UnityEngine;

public class ConstructTask : ICitizenTask
{
    public int Priority { get; private set; }
    public bool IsCompleted { get; private set; }
    public event Action<ICitizenTask, TaskResult> TaskEnded;
    public string Name => "ConstructionTask";

    private BlueprintEntity targetBlueprint;
    private bool isPathGenerated = false;

    public ConstructTask(int priority, BlueprintEntity targetBlueprint)
    {
        this.targetBlueprint = targetBlueprint;
        Priority = priority;
        IsCompleted = false;
        isPathGenerated = false;
    }

    public ICitizenTask CloneTask()
    {
        return new ConstructTask(Priority, targetBlueprint);
    }

    public void Start(ITaskSubmitter submitter)
    {
        submitter.AddCitizenTask(this);
    }

    public void UpdateTask(CitizenEntity citizen, CitizenTaskContext context)
    {
        //using (PerformanceLogger.Sample("Task.ConstructTask"))
        {
            if (IsCompleted) return;

            if (targetBlueprint == null || !targetBlueprint.IsValid)
            {
                EndTask(TaskResult.Success);
                return;
            }

            if (!isPathGenerated)
            {
                context.PathFinding.FillPath(citizen.Path, citizen.PathChanged, citizen.WorldPosition, targetBlueprint.InteractPosition);
                isPathGenerated = true;
            }

            if (!citizen.HasReachedTarget)
            {
                citizen.MoveAlongPath(context.GridSystem);
                return;
            }
            else
            {
                targetBlueprint.Execute(citizen);
                if (targetBlueprint.IsCompleted)
                {
                    EndTask(TaskResult.Success);
                    return;
                }
            }
        }
    }

    public bool CanBeDoneByCitizen(CitizenEntity citizen)
    {
        return true;
    }

    public void Cancel()
    {
        IsCompleted = true;
        targetBlueprint = null;
    }

    private void EndTask(TaskResult result)
    {
        IsCompleted = true;
        TaskEnded?.Invoke(this, result);
    }
}
