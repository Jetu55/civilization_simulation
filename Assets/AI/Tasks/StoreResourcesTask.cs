using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StoreResourcesTask : ICitizenTask
{
    public int Priority => 99;
    public bool IsCompleted { get; private set; }

    private BuildingEntity targetStorage;
    private bool isPathGenerated = false;

    public void UpdateTask(CitizenEntity citizen, CitizenTaskContext context)
    {
        if(IsCompleted) return;

        if(targetStorage == null || !targetStorage.IsValid)
        {
            if (!GetBuilding(citizen.WorldPosition, BuildingType.Storage, out targetStorage, context))
            {
                Cancel();
                return;
            }
            isPathGenerated = false;
        }

        if(!isPathGenerated)
        {
            Vector3 targetPos = new Vector3(targetStorage.Position.x-0.5f, 0, targetStorage.Position.y-0.5f);
            context.PathFinding.FillPath(citizen.Path, citizen.WorldPosition, targetPos);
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
            Cancel();
        }
    }

    public void Cancel()
    {
        IsCompleted = true;
        targetStorage = null;
    }

    private bool GetBuilding(Vector3 pos, BuildingType buildingType, out BuildingEntity building, CitizenTaskContext context)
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
