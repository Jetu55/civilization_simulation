using System;

public class GridEvents
{
    //Called when the given grids data changes
    public event Action<GridNode> OnGridChanged;
    public void InvokeGridChanged(GridNode node)
    {
        OnGridChanged?.Invoke(node);
    }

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
}
