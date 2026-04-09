using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ConstructTask : ICitizenTask
{
    public int Priority { get; private set; }
    public bool IsCompleted { get; private set; }

    private BlueprintEntity targetBlueprint;
    private bool isPathGenerated = false;
    private bool isClearingTask;

    public ConstructTask(int priority, BlueprintEntity targetBlueprint)
    {
        this.targetBlueprint = targetBlueprint;
        Priority = priority;
        IsCompleted = false;
        isPathGenerated = false;
    }

    public void UpdateTask(CitizenEntity citizen, CitizenTaskContext context)
    {
        if (IsCompleted) return;

        if (targetBlueprint == null || !targetBlueprint.IsValid)
        {
            Complete();
            return;
        }

        if (!isPathGenerated)
        {
            Vector3 targetPos = new Vector3(targetBlueprint.Position.x + 0.5f, 0, targetBlueprint.Position.y - 0.5f);
            context.PathFinding.FillPath(citizen.Path, citizen.WorldPosition, targetPos);
            isPathGenerated = true;
        }

        if (!citizen.HasReachedTarget)
        {
            citizen.MoveAlongPath();
            return;
        }
        else
        {
            targetBlueprint.Execute(citizen);
            if (targetBlueprint.IsCompleted)
            {
                Complete();
            }
        }
    }

    public void Cancel()
    {
        IsCompleted = true;
        targetBlueprint = null;
    }
    public void Complete()
    {
        IsCompleted = true;
        targetBlueprint = null;
    }
}
