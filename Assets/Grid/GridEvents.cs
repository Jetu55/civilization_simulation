using System;

public class GridEvents
{
    //Called when the given grids data changes
    public event Action<GridNode> OnGridChanged;
    public void InvokeGridChanged(GridNode node)
    {
        OnGridChanged?.Invoke(node);
    }

    ////Called when a grid biome is changed, x, z coordinates, and to which type
    //public event Action<int, int, BiomeDataSO> OnBiomeChanged;
    //public void InvokeOnBiomeChanged(int x, int z, BiomeDataSO biomeData)
    //{
    //    OnBiomeChanged?.Invoke(x, z, biomeData);
    //}
}
