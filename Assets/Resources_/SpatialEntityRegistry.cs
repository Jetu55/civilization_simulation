using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SpatialEntityRegistry : IDisposable
{
    private const int SECTOR_SIZE = 50;

    //Todo kibővíteni majd az épületekkel.

    private Dictionary<Vector2Int, Dictionary<ResourceGroup, HashSet<ResourceEntity>>> registry;
    private GridEvents gridEvents;
    public void Dispose()
    {
        gridEvents.OnEntityAdded -= OnEntityAdded;
        gridEvents.OnEntityRemoved -= OnEntityRemoved;
    }

    public SpatialEntityRegistry(GridEvents gridEvents)
    {
        if (gridEvents == null) throw new ArgumentNullException(nameof(gridEvents));
        registry = new Dictionary<Vector2Int, Dictionary<ResourceGroup, HashSet<ResourceEntity>>>();

        this.gridEvents = gridEvents;
        gridEvents.OnEntityAdded += OnEntityAdded;
        gridEvents.OnEntityRemoved += OnEntityRemoved;
    }

    private void OnEntityAdded(IGridEntity entity)
    {
        if(entity is ResourceEntity resource)
        {
            ResourceGroup group = resource.ResourceData.ResourceGroup;
            Vector2Int sector = GetSector(resource.Position);
            if (!registry.ContainsKey(sector))
            {
                registry[sector] = new Dictionary<ResourceGroup, HashSet<ResourceEntity>>();
            }
            if (!registry[sector].ContainsKey(group))
            {
                registry[sector][group] = new HashSet<ResourceEntity>();
            }
            registry[sector][group].Add(resource);
        }
    }

    private void OnEntityRemoved(IGridEntity entity)
    {
        if (entity is ResourceEntity resource)
        {
            ResourceGroup group = resource.ResourceData.ResourceGroup;
            Vector2Int sector = GetSector(resource.Position);

            if (registry.ContainsKey(sector) && registry[sector].ContainsKey(group))
            {
                registry[sector][group].Remove(resource);
            }
        }
    }

    //Converts world position into sector coordinate, and returns the sector coordinate
    private Vector2Int GetSector(Vector2Int worldPos)
    {                                //x                         z
        return new Vector2Int(worldPos.x / SECTOR_SIZE, worldPos.y / SECTOR_SIZE);
    }

    private IEnumerable<ResourceEntity> GetResourcesInSector(Vector2Int sector, ResourceGroup group)
    {
        if (registry.ContainsKey(sector) && registry[sector].ContainsKey(group))
        {
            return registry[sector][group];
        }
        return null;
    }

    /// <summary>
    /// It only checks the border sectors of the square
    /// </summary>
    /// <param name="gridWorldPos">World position of the center sector</param>
    /// <param name="group">Which resource group </param>
    /// <param name="iterationRadius">Iteration width and height, 0 is only the center, 1 is the 3x3 squares border, 2 is the 5x5 squares border...</param>
    /// <returns>The resources in the first sector that contains any from the resource group or null if no resources were found</returns>
    public IEnumerable<ResourceEntity> GetResources(Vector2Int gridWorldPos, ResourceGroup group, int iterationRadius)
    {
        Vector2Int centerSector = GetSector(gridWorldPos);
        IEnumerable<ResourceEntity> list = null;

        if (iterationRadius == 0)
        {
            list = GetResourcesInSector(centerSector, group);
            if (list != null)
            {
                foreach (ResourceEntity entity in list)
                {
                    yield return entity;
                }
            }
            yield break;
        }

        for (int x = -iterationRadius; x <= iterationRadius; x++)
        {
            list = GetResourcesInSector(new Vector2Int(centerSector.x + x, centerSector.y + iterationRadius), group);
            if (list != null)
            {
                foreach (ResourceEntity entity in list)
                {
                    yield return entity;
                }
            }
            list = GetResourcesInSector(new Vector2Int(centerSector.x + x, centerSector.y - iterationRadius), group);
            if (list != null)
            {
                foreach (ResourceEntity entity in list)
                {
                    yield return entity;
                }
            }
        }

        for (int y = -iterationRadius + 1; y <= iterationRadius - 1; y++)
        {
            list = GetResourcesInSector(new Vector2Int(centerSector.x - iterationRadius, centerSector.y + y), group);
            if (list != null)
            {
                foreach (ResourceEntity entity in list)
                {
                    yield return entity;
                }
            }
            list = GetResourcesInSector(new Vector2Int(centerSector.x + iterationRadius, centerSector.y + y), group);
            if (list != null)
            {
                foreach (ResourceEntity entity in list)
                {
                    yield return entity;
                }
            }
        }
    }

    public IEnumerable<ResourceEntity> GetResources(Vector3 worldPos, ResourceGroup group, int iterationRadius)
    {
        Vector2Int gridWorldPosition = new Vector2Int((int)worldPos.x, (int)worldPos.z);
        return GetResources(gridWorldPosition, group, iterationRadius);
    }
}
