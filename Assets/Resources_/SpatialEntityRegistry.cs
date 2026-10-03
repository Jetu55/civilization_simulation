using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SpatialEntityRegistry : IDisposable
{
    private const int SECTOR_SIZE = 50;

    private Dictionary<Vector2Int, Dictionary<ResourceGroup, HashSet<ResourceEntity>>> resourceRegistry;
    private Dictionary<Vector2Int, Dictionary<BuildingType, HashSet<BuildingEntity>>> buildingRegistry;
    private GridEvents gridEvents;
    public void Dispose()
    {
        gridEvents.OnEntityAdded -= OnEntityAdded;
        gridEvents.OnEntityRemoved -= OnEntityRemoved;
    }

    public SpatialEntityRegistry(GridEvents gridEvents)
    {
        if (gridEvents == null) throw new ArgumentNullException(nameof(gridEvents));
        resourceRegistry = new Dictionary<Vector2Int, Dictionary<ResourceGroup, HashSet<ResourceEntity>>>();
        buildingRegistry = new Dictionary<Vector2Int, Dictionary<BuildingType, HashSet<BuildingEntity>>>();

        this.gridEvents = gridEvents;
        gridEvents.OnEntityAdded += OnEntityAdded;
        gridEvents.OnEntityRemoved += OnEntityRemoved;
    }

    private void OnEntityAdded(IGridEntity entity)
    {
        if (entity is ResourceEntity resource)
        {
            ResourceGroup group = resource.ResourceData.ResourceGroup;
            Vector2Int sector = GetSector(resource.Position);
            if (!resourceRegistry.ContainsKey(sector))
            {
                resourceRegistry[sector] = new Dictionary<ResourceGroup, HashSet<ResourceEntity>>();
            }
            if (!resourceRegistry[sector].ContainsKey(group))
            {
                resourceRegistry[sector][group] = new HashSet<ResourceEntity>();
            }
            resourceRegistry[sector][group].Add(resource);
        }
        else if (entity is BuildingEntity building)
        {
            Debug.Log("Building ID: " + building.OwnerID);
            Vector2Int sector = GetSector(building.Position);
            if(!buildingRegistry.ContainsKey(sector))
            {
                buildingRegistry[sector] = new Dictionary<BuildingType, HashSet<BuildingEntity>>();
            }

            foreach (BuildingType interfaceType in building.ModuleTypes)
            {
                if (!buildingRegistry[sector].ContainsKey(interfaceType))
                {
                    buildingRegistry[sector][interfaceType] = new HashSet<BuildingEntity>();
                }
                buildingRegistry[sector][interfaceType].Add(building);
            }
        }
    }

    private void OnEntityRemoved(IGridEntity entity)
    {
        if (entity is ResourceEntity resource)
        {
            ResourceGroup group = resource.ResourceData.ResourceGroup;
            Vector2Int sector = GetSector(resource.Position);

            if (resourceRegistry.ContainsKey(sector) && resourceRegistry[sector].ContainsKey(group))
            {
                resourceRegistry[sector][group].Remove(resource);
            }
        }
        else if (entity is BuildingEntity building)
        {
            Vector2Int sector = GetSector(building.Position);

            foreach (BuildingType interfaceType in building.ModuleTypes)
            {
                if (buildingRegistry.ContainsKey(sector) && buildingRegistry[sector].ContainsKey(interfaceType))
                {
                    buildingRegistry[sector][interfaceType].Remove(building);
                }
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
        if (resourceRegistry.ContainsKey(sector) && resourceRegistry[sector].ContainsKey(group))
        {
            return resourceRegistry[sector][group];
        }
        return null;
    }

    private IEnumerable<BuildingEntity> GetBuildingsInSector(Vector2Int sector, BuildingType type)
    {
        if (buildingRegistry.ContainsKey(sector) && buildingRegistry[sector].ContainsKey(type))
        {
            return buildingRegistry[sector][type];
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
    public IEnumerable<T> GetEntities<T>(Vector2Int gridWorldPos, int iterationRadius, Func<Vector2Int, IEnumerable<T>> GetFromSector) where T : class, IGridEntity
    {
        Vector2Int centerSector = GetSector(gridWorldPos);
        IEnumerable<T> list = null;

        if (iterationRadius == 0)
        {
            list = GetFromSector(centerSector);
            if (list != null)
            {
                foreach (T entity in list)
                {
                    yield return entity;
                }
            }
            yield break;
        }

        for (int x = -iterationRadius; x <= iterationRadius; x++)
        {
            list = GetFromSector(new Vector2Int(centerSector.x + x, centerSector.y + iterationRadius));
            if (list != null)
            {
                foreach (T entity in list)
                {
                    yield return entity;
                }
            }
            list = GetFromSector(new Vector2Int(centerSector.x + x, centerSector.y - iterationRadius));
            if (list != null)
            {
                foreach (T entity in list)
                {
                    yield return entity;
                }
            }
        }

        for (int y = -iterationRadius + 1; y <= iterationRadius - 1; y++)
        {
            list = GetFromSector(new Vector2Int(centerSector.x - iterationRadius, centerSector.y + y));
            if (list != null)
            {
                foreach (T entity in list)
                {
                    yield return entity;
                }
            }
            list = GetFromSector(new Vector2Int(centerSector.x + iterationRadius, centerSector.y + y));
            if (list != null)
            {
                foreach (T entity in list)
                {
                    yield return entity;
                }
            }
        }
    }

    public IEnumerable<ResourceEntity> GetResources(Vector3 worldPos, ResourceGroup group, int iterationRadius)
    {
        using (PerformanceLogger.Sample("SpatialEntityRegistry.GetResources"))
        {
            Vector2Int gridWorldPosition = new Vector2Int((int)worldPos.x, (int)worldPos.z);
            return GetEntities(gridWorldPosition, iterationRadius, sector => GetResourcesInSector(sector, group));
        }
    }

    public IEnumerable<BuildingEntity> GetBuildings(Vector3 worldPos, BuildingType type, int iterationRadius)
    {
        using (PerformanceLogger.Sample("SpatialEntityRegistry.GetBuildings"))
        {
            Vector2Int gridWorldPosition = new Vector2Int((int)worldPos.x, (int)worldPos.z);
            return GetEntities(gridWorldPosition, iterationRadius, sector => GetBuildingsInSector(sector, type));
        }
    }
}
