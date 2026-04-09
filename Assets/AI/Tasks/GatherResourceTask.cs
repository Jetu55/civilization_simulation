using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GatherResourceTask : ICitizenTask
{
    public int Priority { get; private set; }
    public bool IsCompleted { get; private set; }

    private ResourceGroup targetGroup;
    private ResourceEntity targetResource;
    private bool isPathGenerated = false;
    private bool isClearingTask;

    public GatherResourceTask(ResourceGroup targetGroup, int priority, ResourceEntity resourceEntity = null, bool isClearingTask = false)
    {
        this.targetGroup = targetGroup;
        this.targetResource = resourceEntity;
        this.isClearingTask = isClearingTask;
        Priority = priority;
        IsCompleted = false;
    }

    public void UpdateTask(CitizenEntity citizen, CitizenTaskContext context)
    {
        if(IsCompleted) return;

        if(targetResource == null || !targetResource.IsValid)
        {
            targetResource = GetResource(citizen, context);

            if(isClearingTask)
            {
                Complete();
                return;
            }

            if (targetResource == null)
            {
                Cancel();
                return;
            }
            isPathGenerated = false;
        }

        if(!isPathGenerated)
        {
            Vector3 targetPos = new Vector3(targetResource.Position.x+0.5f, 0, targetResource.Position.y+0.5f);
            context.PathFinding.FillPath(citizen.Path, citizen.WorldPosition, targetPos);
            isPathGenerated = true;
        }
        
        if(!citizen.HasReachedTarget)
        {
            citizen.MoveAlongPath();
            return;
        }
        else
        {
            targetResource.Execute(citizen);
            if (citizen.RemainingCarryCapacity <= 0)
            {
                if(isClearingTask && targetResource != null && targetResource.IsValid)
                {
                    context.TaskSubmitter.AddCitizenTask(new GatherResourceTask(targetGroup, Priority, targetResource, true));
                }
                Complete();
            }
        }
    }

    public void Cancel()
    {
        IsCompleted = true;
        targetResource = null;
    }
    public void Complete()
    {
        IsCompleted = true;
        targetResource = null;
    }

    public ResourceEntity GetResource(CitizenEntity citizen, CitizenTaskContext context)
    {
        for (int i = 0; i < context.MaxSearchIterations; i++)
        {
            IEnumerable<ResourceEntity> enumer = context.SpatialEntityRegistry.GetResources(citizen.WorldPosition, targetGroup, i);
            if (enumer != null)
            {
                List<ResourceEntity> list = enumer.Where(r => context.GridSystem.GetNode(r.Position).OwnerID == context.CivID || context.GridSystem.GetNode(r.Position).OwnerID == 0).ToList();

                if (list.Count > 0)
                {
                    return list[Random.Range(0, list.Count)];
                }
            }
        }
        return null;
    }
}
