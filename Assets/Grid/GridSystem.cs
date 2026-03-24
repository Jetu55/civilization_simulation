using System;
using System.Collections.Generic;
using System.Security.Principal;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class GridSystem
{
    private List<BiomeDataSO> biomeList;
    private GridNodeData[] grids; //references to the GridNodes
    private Dictionary<int, IGridEntity> entities = new Dictionary<int, IGridEntity>();

    public float GridSize {  get; private set; }
    public int Width { get; private set; } //width of the GridSystem
    public int Height { get; private set; } //height of the GridSystem

    private readonly GridEvents gridEvent; //the grids event system
    private readonly ILogger logger;
    private readonly IntIDProvider idProvider = new IntIDProvider();


    public GridSystem(int width, int height, GridEvents gridEvent, float gridSize, ILogger logger, List<BiomeDataSO> biomeList)
    {
        if (width <= 0) throw new ArgumentException("Width must be greater than 0 " + nameof(width));
        if (height <= 0) throw new ArgumentException("Height must be greater than 0 " + nameof(height));
        if (gridEvent == null) throw new ArgumentNullException(nameof(gridEvent));
        if (logger == null) throw new ArgumentNullException(nameof(logger));
        if (biomeList == null) throw new ArgumentNullException(nameof(biomeList));

        Width = width;
        Height = height;
        GridSize = gridSize;
        this.gridEvent = gridEvent;
        this.logger = logger;
        this.biomeList = biomeList;

        grids = new GridNodeData[width * height];
        FillGrid();
    }

    public void SetBiome(int x, int z, byte biomeIndex)
    {
        grids[x + z * Width].BiomeIndex = biomeIndex;
        gridEvent.InvokeGridChanged(grids[x + z * Width]);
    }

    public BiomeDataSO GetBiomeData(int x, int z)
    {
        return biomeList[grids[x + z * Width].BiomeIndex];
    }

    //direct access for the GridGenerator
    public void InitialSetBiome(int x, int z, byte biomeIndex)
    {
        grids[x + z * Width].BiomeIndex = biomeIndex;
    }

    public void AddEntity(int x, int z, IGridEntity entity)
    {
        int ID;
        if (!idProvider.TryGetID(out ID))
        {
            Debug.LogWarning("GridSystem entites reached the limit");
            return;
        }
        for (int i = 0; i < entity.Width; i++)
        {
            for (int j = 0; j < entity.Height; j++)
            {
                int currentX = x + i;
                int currentZ = z + j;
                if (currentX < Width && currentZ < Height)
                {
                    int index = currentX + currentZ * Width;

                    entities[ID] = entity;

                    grids[index].GridEntityID = ID;
                    //grids[index].GridEntity = entity;
                    grids[index].IsWalkable = entity.IsWalkable;
                }
            }
        }

        int lockRadius = entity.LockRadius;

        for (int i = -lockRadius; i < entity.Width+lockRadius; i++)
        {
            for (int j = -lockRadius; j < entity.Height+lockRadius; j++)
            {
                int currentX = x + i;
                int currentZ = z + j;
                if (currentX < Width && currentZ < Height && currentX >= 0 && currentZ >= 0)
                {
                    int index = currentX + currentZ * Width;
                    grids[index].Locks += 1;
                }
            }
        }

        gridEvent.InvokeEntityAdded(entity);
    }

    public void RemoveEntity(int x, int z)
    {
        int index = x + z * Width;
        int id = grids[index].GridEntityID;
        IGridEntity entityToRemove = entities[id];

        for (int i = 0; i < entityToRemove.Width; i++)
        {
            for (int j = 0; j < entityToRemove.Height; j++)
            {
                int currentX = x + i;
                int currentZ = z + j;
                if (currentX < Width && currentZ < Height)
                {
                    index = currentX + currentZ * Width;
                    idProvider.RemoveID(id);
                    grids[index].GridEntityID = -1;
                    grids[index].IsWalkable = true;
                }
            }
        }

        int lockRadius = entityToRemove.LockRadius;

        for (int i = -lockRadius; i < entityToRemove.Width + lockRadius; i++)
        {
            for (int j = -lockRadius; j < entityToRemove.Height + lockRadius; j++)
            {
                int currentX = x + i;
                int currentZ = z + j;
                if (currentX < Width && currentZ < Height && currentX >= 0 && currentZ >= 0)
                {
                    index = currentX + currentZ * Width;
                    grids[index].Locks -= 1;
                }
            }
        }

        gridEvent.InvokeEntityRemoved(entityToRemove);
    }

    public GridNodeData GetNode(int x, int z)
    {
        return grids[x + z * Width]; 
    }

    public GridNodeData GetNode(Vector2Int pos) => GetNode(pos.x, pos.y);

    //public GridNodeData GetNodeFromWorldPosition(Vector3 hitPoint)
    //{
    //    int x = Mathf.FloorToInt(hitPoint.x / GridSize);
    //    int z = Mathf.FloorToInt(hitPoint.z / GridSize);
    //    if(x >= 0 && x < Width && z >= 0 && z < Height)
    //    {
    //        return grids[x + z * Width];
    //    }
    //    return null;
    //}

    public bool IsGridWalkable(int x, int z)
    {
        return grids[x + z * Width].IsWalkable;
    }

    public bool IsGridWalkable(Vector2Int pos)
    {
        return grids[pos.x + pos.y * Width].IsWalkable;
    }

    public bool IsGridWalkable(Vector3 worldPos)
    {
        int x = Mathf.FloorToInt(worldPos.x / GridSize);
        int z = Mathf.FloorToInt(worldPos.z / GridSize);
        if (x >= 0 && x < Width && z >= 0 && z < Height)
        {
            return IsGridWalkable(x, z);
        }
        return false;
    }

    public string ToString(int x, int z)
    {
        GridNodeData node = grids[x + z * Width];
        return $"X: {x}, Z: {z}, Biome Name: {biomeList[node.BiomeIndex].BiomeName}, Entity: {entities[node.GridEntityID]?.ToString() ?? "Empty"}";
    }

    private void FillGrid()
    {
        int totalLength = Width * Height;
        for (int i = 0; i < totalLength; i++)
        {
            grids[i] = new GridNodeData {BiomeIndex = 0, IsWalkable = true, GridEntityID = -1 };
        }
    }
}
