using System;

public class GatherResourceTask : ICitizenTask
{
    public int Priority { get; private set; }
    public bool IsCompleted { get; private set; }
    public event Action<ICitizenTask, TaskResult> TaskEnded;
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
        //using (PerformanceLogger.Sample("Task.GatherResourceTask"))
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
                citizen.MoveAlongPath(context.GridSystem);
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
    }

    public void Cancel()
    {
        EndTask(TaskResult.Interrupted);
    }

    private void EndTask(TaskResult result)
    {
        IsCompleted = true;
        TaskEnded?.Invoke(this, result);
        targetResource = null;
    }

    public bool CanBeDoneByCitizen(CitizenEntity citizen)
    {
        return true;
    }
}
