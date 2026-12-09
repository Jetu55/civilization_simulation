using System;

public class StoreResourcesTask : ICitizenTask
{
    public int Priority => 99;
    public bool IsCompleted { get; private set; }
    public event Action<ICitizenTask, TaskResult> TaskEnded;
    public string Name => "StoreResourceTask";

    private BuildingEntity targetStorage;
    private bool isPathGenerated = false;

    public StoreResourcesTask(BuildingEntity targetStorage = null)
    {
        this.targetStorage = targetStorage;
    }

    public void Start(ITaskSubmitter submitter)
    {
        //ezt közvetlen citizen kapja, ez nem fog kelleni valószínűleg, az éület ResourceRequest egy másik task lesz
        //submitter.AddCitizenTask(this);
    }

    public ICitizenTask CloneTask()
    {
        return new StoreResourcesTask();
    }

    public void UpdateTask(CitizenEntity citizen, CitizenTaskContext context)
    {
        //using (PerformanceLogger.Sample("Task.StoreResourcesTask"))
        {
            if(IsCompleted) return;

            if(targetStorage == null || !targetStorage.IsValid)
            {
                if (!context.TaskQueries.TryGetBuilding(citizen.WorldPosition, BuildingType.Storage, context, out targetStorage))
                {
                    EndTask(TaskResult.Failure);
                    return;
                }
                isPathGenerated = false;
            }

            if(!isPathGenerated)
            {
                context.PathFinding.FillPath(citizen.Path, citizen.PathChanged, citizen.WorldPosition, targetStorage.InteractPosition);
                isPathGenerated= true;
            }
            
            if(!citizen.HasReachedTarget)
            {
                citizen.MoveAlongPath(context.GridSystem);
                return;
            }
            else
            {
                targetStorage.Execute(citizen);
                //Ezt lehet majd bővíteni, hogy interupted ha még nem üres az inventoryja
                EndTask(TaskResult.Success);
                return;
            }
        }
    }

    public void Cancel()
    {
        IsCompleted = true;
        targetStorage = null;
    }

    private void EndTask(TaskResult result)
    {
        IsCompleted = true;
        TaskEnded?.Invoke(this, result);
    }

    public bool CanBeDoneByCitizen(CitizenEntity citizen)
    {
        return true;
    }
}
