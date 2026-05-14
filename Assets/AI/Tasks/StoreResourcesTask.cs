using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class StoreResourcesTask : ICitizenTask
{
    public int Priority => 99;
    public bool IsCompleted { get; private set; }
    public event Action<ICitizenTask, TaskResult> OnTaskEnded;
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
        if(IsCompleted) return;

        if(targetStorage == null || !targetStorage.IsValid)
        {
            if (!TryGetBuilding(citizen.WorldPosition, BuildingType.Storage, out targetStorage, context))
            {
                EndTask(TaskResult.Failure);
                return;
            }
            isPathGenerated = false;
        }

        if(!isPathGenerated)
        {
            Vector3 targetPos = new Vector3(targetStorage.Position.x-0.5f, 0, targetStorage.Position.y-0.5f);
            context.PathFinding.FillPath(citizen.Path, citizen.PathChanged, citizen.WorldPosition, targetPos);
            isPathGenerated= true;
        }
        
        if(!citizen.HasReachedTarget)
        {
            citizen.MoveAlongPath();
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

    public void Cancel()
    {
        IsCompleted = true;
        targetStorage = null;
    }

    private void EndTask(TaskResult result)
    {
        IsCompleted = true;
        OnTaskEnded?.Invoke(this, result);
    }

    public bool CanBeDoneByCitizen(CitizenEntity citizen)
    {
        return true;
    }

    private bool TryGetBuilding(Vector3 pos, BuildingType buildingType, out BuildingEntity building, CitizenTaskContext context)
    {
        for (int i = 0; i < context.MaxSearchIterations; i++)
        {
            IEnumerable<BuildingEntity> enumer = context.SpatialEntityRegistry.GetBuildings(pos, buildingType, i);
            if (enumer != null)
            {
                List<BuildingEntity> list = enumer.Where(x => x.OwnerID == context.CivID).ToList();

                if (list.Count > 0)
                {
                    building = list[Random.Range(0, list.Count)];
                    return true;
                }
            }
        }
        building = null;
        return false;
    }
}
