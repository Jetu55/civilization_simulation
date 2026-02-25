using System;

public class GridEvents
{
    //Called when the given grids data changes
    public event Action<GridNode> OnGridChanged;
    public void InvokeGridChanged(GridNode node)
    {
        OnGridChanged?.Invoke(node);
    }
}
