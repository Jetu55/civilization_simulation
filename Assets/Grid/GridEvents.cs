using System;
using UnityEngine;

public class GridEvents
{
    //Called when the given grids data changes
    public event Action<int, int, GridNodeData> OnGridChanged;
    public void InvokeGridChanged(int x, int z, GridNodeData node) => OnGridChanged?.Invoke(x, z, node);


    //called when an entity is added to the grid
    public event Action<IGridEntity> OnEntityAdded;
    public void InvokeEntityAdded(IGridEntity entity)
    {
        OnEntityAdded?.Invoke(entity);
    }


    //called when an entity is removed from the grid
    public event Action<IGridEntity> OnEntityRemoved;
    public void InvokeEntityRemoved(IGridEntity entity)
    {
        OnEntityRemoved?.Invoke(entity);
    }


    public event Action<IGridEntity> OnRemoveEntity;
    public void InvokeRemoveEntity(IGridEntity entity)
    {
        OnRemoveEntity?.Invoke(entity);
    }
}
