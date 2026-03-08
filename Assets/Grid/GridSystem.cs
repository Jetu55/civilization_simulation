using System;
using UnityEngine;

public class GridSystem
{
    private GridNode[,] grids; //references to the GridNodes
    private float gridSize;
    public int Width { get; private set; } //width of the GridSystem
    public int Height { get; private set; } //height of the GridSystem
    private readonly GridEvents gridEvent; //the grids event system
    private readonly ILogger logger;


    public GridSystem(int width, int height, GridEvents gridEvent, float gridSize, ILogger logger)
    {
        if (width <= 0) throw new ArgumentException("Width must be greater than 0 " + nameof(width));
        if (height <= 0) throw new ArgumentException("Height must be greater than 0 " + nameof(height));
        if (gridEvent == null) throw new ArgumentNullException(nameof(gridEvent));
        if (logger == null) throw new ArgumentNullException(nameof(logger));

        grids = new GridNode[width, height];
        Width = width;
        Height = height;
        this.gridSize = gridSize;
        this.gridEvent = gridEvent;
        this.logger = logger;
        FillGrid();
    }

    public void SetBiome(int x, int z, BiomeDataSO biomeData)
    {
        grids[x,z].ChangeBiomeData(biomeData);
        gridEvent.InvokeGridChanged(grids[x,z]);
    }

    //direct access for the GridGenerator
    public void InitialSetBiome(int x, int z, BiomeDataSO biomeData)
    {
        grids[x, z].ChangeBiomeData(biomeData);
    }

    public void AddEntity(int x, int z, IGridEntity entity)
    {
        grids[x,z].PlaceEntity(entity);
        gridEvent.InvokeEntityAdded(grids[x,z].GridEntity);
    }

    public void RemoveEntity(int x, int z)
    {
        IGridEntity entityToRemove = grids[x, z].GridEntity;
        if(entityToRemove != null)
        {
            grids[x, z].RemoveEntity();
            gridEvent.InvokeEntityRemoved(entityToRemove);
        }
    }

    public GridNode GetNode(int x, int z)
    {
        return grids[x,z]; 
    }

    public GridNode GetNodeFromWorldPosition(Vector3 hitPoint)
    {
        int x = Mathf.FloorToInt(hitPoint.x / gridSize);
        int z = Mathf.FloorToInt(hitPoint.z / gridSize);
        if(x >= 0 && x < Width && z >= 0 && z < Height)
        {
            return grids[x,z];
        }
        return null;
    }

    public bool IsGridWalkable(int x, int z)
    {
        return grids[x, z].IsWalkable;
    }

    public bool IsGridWalkable(Vector2Int pos)
    {
        return grids[pos.x, pos.y].IsWalkable;
    }

    public bool IsGridWalkable(Vector3 worldPos)
    {
        GridNode node = GetNodeFromWorldPosition(worldPos);
        if(node != null)
        {
            return node.IsWalkable;
        }
        else
        {
            return false;
        }
    }

    private void FillGrid()
    {
        for (int x = 0; x < Width; x++)
        {
            for (int z = 0; z < Height; z++)
            {
                grids[x, z] = new GridNode(x, z, null);
            }
        }
    }
}
