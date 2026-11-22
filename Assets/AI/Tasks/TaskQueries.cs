using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class TaskQueries
{
    private bool TryGetEntity<T>(Vector3 pos, Func<int, IEnumerable<T>> list, Func<T,bool> condition, CitizenTaskContext context, out T entity) where T : class, IGridEntity
    {
        using(PerformanceLogger.Sample("SpatialEntityRegistry.GetEntities"))
        {
            for (int i = 0; i <= context.MaxSearchIterations; i++)
            {
                IEnumerable<T> enumer = list(i);
                if (enumer != null)
                {
                    List<T> finList = enumer.Where(x => condition(x)).ToList();

                    if (finList.Count() > 0)
                    {
                        entity = finList[Random.Range(0, finList.Count())];
                        return true;
                    }
                }
            }
            entity = null;
            return false;
        }
    }

    public bool TryGetResource(ResourceGroup targetGroup, Vector3 pos, CitizenTaskContext context, out ResourceEntity resource)
    {
        if(TryGetEntity(
            pos,
            i => context.SpatialEntityRegistry.GetResources(pos, targetGroup, i),
            entity => { return context.GridSystem.GetNode(entity.Position).OwnerID == context.CivID || context.GridSystem.GetNode(entity.Position).OwnerID == 0; },
            context,
            out ResourceEntity foundResource
            )
          )
        {
            resource = foundResource;
            return true;
        }
        resource = null;
        return false;
    }

    public bool TryGetBuilding(Vector3 pos, BuildingType buildingType, CitizenTaskContext context, out BuildingEntity building)
    {
        if(TryGetEntity(
                pos,
                i => context.SpatialEntityRegistry.GetBuildings(pos, buildingType, i),
                entity => { return entity.OwnerID == context.CivID; },
                context,
                out BuildingEntity foundBuilding
                )
          )
        {
            building = foundBuilding;
            return true;
        }
        building = null;
        return false;
    }

    public bool TryGetModule<T>(BuildingEntity entity, BuildingType type, out T module) where T : class, IBuildingModule
    {
        if(entity.TryGetModule(type, out T foundModule))
        {
            module = foundModule;
            return true;
        }
        module = null;
        return false;
    }
}
