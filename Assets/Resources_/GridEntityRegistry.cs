using System;
using System.Collections.Generic;

public class GridEntityRegistry : IDisposable
{
    //Todo kibővíteni majd az épületekkel.
    private Dictionary<ResourceGroup, HashSet<ResourceEntity>> registry;
    private GridEvents gridEvents;
    public void Dispose()
    {
        gridEvents.OnEntityAdded -= OnEntityAdded;
        gridEvents.OnEntityRemoved -= OnEntityRemoved;
    }

    public GridEntityRegistry(GridEvents gridEvents)
    {
        if (gridEvents == null) throw new ArgumentNullException(nameof(gridEvents));
        registry = new Dictionary<ResourceGroup, HashSet<ResourceEntity>>();

        this.gridEvents = gridEvents;
        gridEvents.OnEntityAdded += OnEntityAdded;
        gridEvents.OnEntityRemoved += OnEntityRemoved;
    }

    private void OnEntityAdded(IGridEntity entity)
    {
        if(entity is ResourceEntity resource)
        {
            ResourceGroup group = resource.ResourceData.ResourceGroup;
            if (!registry.ContainsKey(group))
            {
                registry.Add(group, new HashSet<ResourceEntity>());
            }
            registry[group].Add(resource);
        }
    }

    private void OnEntityRemoved(IGridEntity entity)
    {
        if (entity is ResourceEntity resource)
        {
            ResourceGroup group = resource.ResourceData.ResourceGroup;
            if (!registry.ContainsKey(group))
            {
                registry.Add(group, new HashSet<ResourceEntity>());
            }
            if (registry[group].Contains(resource))
            {
                registry.Remove(group);
            }
        }
    }

    //Todo GetClosest Resource
}
