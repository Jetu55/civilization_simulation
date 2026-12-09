using System;
using UnityEngine;

public class EatFoodTask : ICitizenTask
{
    public string Name => "EatFoodTask";
    public int Priority { get; private set; }
    public bool IsCompleted { get; private set; } = false;
    public event Action<ICitizenTask, TaskResult> TaskEnded;

    private BuildingEntity storage;
    private StorageModule storageModule;
    private bool isPathGenerated = false;

    public ICitizenTask CloneTask()
    {
        return new EatFoodTask();
    }

    public void UpdateTask(CitizenEntity citizen, CitizenTaskContext context)
    {
        //using (PerformanceLogger.Sample("Task.EatFoodTask"))
        {
            if (IsCompleted) return;

            if (storage == null || !storage.IsValid)
            {
                if(storage != null && !storage.IsValid)
                {
                    EndTask(TaskResult.Failure);
                    return;
                }

                if (!context.TaskQueries.TryGetBuilding(citizen.WorldPosition, BuildingType.Storage, context, out storage))
                {
                    EndTask(TaskResult.Failure);
                    return;
                }
                if (!context.TaskQueries.TryGetModule(storage, BuildingType.Storage, out storageModule))
                {
                    EndTask(TaskResult.Failure);
                    return;
                }
                isPathGenerated = false;
            }

            if (!isPathGenerated)
            {
                context.PathFinding.FillPath(citizen.Path, citizen.PathChanged, citizen.WorldPosition, storage.InteractPosition);
                isPathGenerated = true;
            }
            if (!citizen.HasReachedTarget)
            {
                citizen.MoveAlongPath(context.GridSystem);
                return;
            }
            else
            {
                float foodAcquired = storageModule.RemoveResource(ResourceGroup.Food, citizen.GetHungerAmount);
                if(foodAcquired > 0)
                {
                    citizen.Eat(foodAcquired);
                    EndTask(TaskResult.Success);
                    return;
                }
                else
                {
                    EndTask(TaskResult.Interrupted);
                    return;
                }
            }
        }
    }

    public void Start(ITaskSubmitter submitter)
    {
        //Ezt direktben az embernek kell adni
    }

    public void Cancel()
    {
        EndTask(TaskResult.Failure);
    }
    public bool CanBeDoneByCitizen(CitizenEntity citizen)
    {
        return true;
    }

    private void EndTask(TaskResult result)
    {
        IsCompleted = true;
        storage = null;
        TaskEnded?.Invoke(this, result);
    }
}
