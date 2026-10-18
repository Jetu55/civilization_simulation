using System;
using System.Collections.Generic;
using UnityEngine;

public class GridSystem : IDisposable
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

    const int TERRITORY_EXPANDER_EXTRA_RANGE = 10;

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

        gridEvent.OnRemoveEntity += RemoveEntity;
    }

    public void Dispose()
    {
        gridEvent.OnRemoveEntity -= RemoveEntity;
    }

    public bool TryGetEntity(int x, int z, out IGridEntity entity)
    {
        GridNodeData node = GetNode(x, z);
        if (entities.TryGetValue(node.GridEntityID, out entity)) return true;
        return false;
    }

    public void SetBiome(int x, int z, byte biomeIndex)
    {
        grids[x + z * Width].BiomeIndex = biomeIndex;
        gridEvent.InvokeGridChanged(x, z, grids[x + z * Width]);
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
        //Debug.Log($"AddEntity called: {entity}");
        if (!idProvider.TryGetID(out int ID))
        {
            Debug.LogWarning("GridSystem entites reached the limit");
            return;
        }
        entities[ID] = entity;

        EntityAction(entity, x, z, (currentX, currentZ) => AddEntityToGrid(currentX, currentZ, entity, ID));

        if (entity is ILockGrid gridLocker)
        {
            LockEntityAction(gridLocker, entity, x, z, AddEntityLock);
        }

        if (entity is ITerritory territory)
        {
            ApplyTerritory(territory, entity.Width, entity.Height, x, z, AddTerritory);
        }

        gridEvent.InvokeEntityAdded(entity);
    }

    public void RemoveEntity(IGridEntity entity)
    {
        RemoveEntity(entity.Position.x, entity.Position.y);
    }

    public void RemoveEntity(int x, int z)
    {
        int index = x + z * Width;
        int id = grids[index].GridEntityID;

        if (id == -1 || !entities.ContainsKey(id)) return;

        IGridEntity entityToRemove = entities[id];

        EntityAction(entityToRemove, x, z, RemoveEntityFromGrid);

        if(entityToRemove is ILockGrid gridlocker)
        {
            LockEntityAction(gridlocker, entityToRemove, x, z, RemoveEntityLock);
        }

        if (entityToRemove is ITerritory territory)
        {
            ApplyTerritory(territory, entityToRemove.Width, entityToRemove.Height, x, z, RemoveTerritory);
        }

        idProvider.RemoveID(id);
        entities[id] = null;
        gridEvent.InvokeEntityRemoved(entityToRemove);
    }

    private void LockEntityAction(ILockGrid gridLocker, IGridEntity entity, int posX, int posZ, Action<int> action)
    {
        int lockRadius = gridLocker.LockRadius;
        for (int i = -lockRadius; i < entity.Width + lockRadius; i++)
        {
            for (int j = -lockRadius; j < entity.Height + lockRadius; j++)
            {
                int currentX = posX + i;
                int currentZ = posZ + j;
                if (currentX < Width && currentZ < Height && currentX >= 0 && currentZ >= 0)
                {
                    int index = currentX + currentZ * Width;
                    action.Invoke(index);
                }
            }
        }
    }
    private void AddEntityLock(int index)
    {
        grids[index].Locks += 1;
    }

    private void RemoveEntityLock(int index)
    {
        grids[index].Locks -= 1;
    }

    private void EntityAction(IGridEntity entity, int posX, int posZ, Action<int, int> action)
    {
        for (int i = 0; i < entity.Width; i++)
        {
            for (int j = 0; j < entity.Height; j++)
            {
                int currentX = posX + i;
                int currentZ = posZ + j;
                if (currentX < Width && currentZ < Height)
                {
                    action.Invoke(currentX, currentZ);
                }
            }
        }
    }

    private void AddEntityToGrid(int currentX, int currentZ, IGridEntity entity, int ID)
    {
        int index = currentX + currentZ * Width;
        grids[index].GridEntityID = ID;
        grids[index].IsWalkable = entity.IsWalkable;
    }

    private void RemoveEntityFromGrid(int currentX, int currentZ)
    {
        int index = currentX + currentZ * Width;
        grids[index].GridEntityID = -1;
        grids[index].IsWalkable = true;
    }

    private void ApplyTerritory(ITerritory territory, int entityWidth, int entityHeight, int posX, int posZ, Action<ITerritory, int> territoryAction)
    {
        int index = 0;
        int maxTerritoryOffestX = entityHeight;
        int maxTerritoryOffsetZ = entityWidth;
        for (int i = -territory.TerritoryRadius; i < territory.TerritoryRadius + maxTerritoryOffestX; i++)
        {
            for (int j = -territory.TerritoryRadius; j < territory.TerritoryRadius + maxTerritoryOffsetZ; j++)
            {
                int currentX = posX + i;
                int currentZ = posZ + j;
                if (currentX < Width && currentZ < Height && currentX >= 0 && currentZ >= 0)
                {
                    index = currentX + currentZ * Width;
                    territoryAction.Invoke(territory, index);
                }
            }
        }
    }

    private void AddTerritory(ITerritory territory, int index)
    {
        if (grids[index].OwnerID == 0)
        {
            grids[index].OwnerID = territory.OwnerID;
            grids[index].TerritoryInfluence += 1;
        }
        else if (grids[index].OwnerID == territory.OwnerID)
        {
            grids[index].TerritoryInfluence += 1;
        }
    }

    private void RemoveTerritory(ITerritory territory, int index)
    {
        if (grids[index].OwnerID == territory.OwnerID)
        {
            grids[index].TerritoryInfluence -= 1;
            if (grids[index].TerritoryInfluence <= 0)
            {
                grids[index].OwnerID = 0;
            }
        }
    }

    public bool CanPlaceEntity(int pX, int pZ, int width, int height, int lockRadius, byte civID)
    {
        int minX = pX;
        int minZ = pZ;
        int maxX = pX + width;
        int maxZ = pZ + height;

        int minLockX = minX - lockRadius;
        int minLockZ = minZ - lockRadius;
        int maxLockX = maxX + lockRadius;
        int maxLockZ = maxZ + lockRadius;

        //check if lock bounds are within the grid system (this also ensures that the building is within the gridsystem)
        if (minLockX < 0 || minLockZ < 0 || maxLockX > Width || maxLockZ > Height) return false;
        //Debug.LogWarning($"Minx: {minX}, maxX: {maxX}, minZ: {minZ}, maxZ: {maxZ}");
        for (int i = minX; i < maxX; i++)
        {
            for (int j = minZ; j < maxZ; j++)
            {
                GridNodeData node = GetNode(i, j);
                if (node.Locks > 0) return false;
                if (node.OwnerID != 0 && node.OwnerID != civID) return false;
            }
        }

        return true;
    }

    public List<ResourceEntity> GetResourcesInArea(int x, int z, int width, int height)
    {
        List<ResourceEntity> resources = new List<ResourceEntity>();
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                int currentX = x + i;
                int currentZ = z + j;
                if (currentX < Width && currentZ < Height)
                {
                    GridNodeData node = GetNode(currentX, currentZ);
                    //Debug.LogError($"Position: {currentX}, {currentZ}");
                    //Debug.Log(ToString(currentX, currentZ));
                    if (node.GridEntityID != -1)
                    {
                        if(entities.TryGetValue(node.GridEntityID, out IGridEntity entity))
                        {
                            if (entity is ResourceEntity resource)
                            {

                                resources.Add(resource);
                            }
                        }
                    }
                }
            }
        }
        return resources;
    }

    public GridNodeData GetNode(int x, int z) => grids[x + z * Width];

    public GridNodeData GetNode(Vector2Int pos) => GetNode(pos.x, pos.y);

    //UI Test
    public bool TryGetUI(int x, int z, out IUIDisplayCollection ui)
    {
        GridNodeData node = GetNode(x, z);
        if(node.GridEntityID != -1)
        {
            if (entities.TryGetValue(node.GridEntityID, out IGridEntity entity))
            {
                ui = entity;
                return true;
            }
        }
        ui = null;
        return false;
    }

    public bool IsGridWalkable(int x, int z) => grids[x + z * Width].IsWalkable;

    public bool IsGridWalkable(Vector2Int pos) => IsGridWalkable(pos.x, pos.y);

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

    //Ez kell mert jelenlegi logika alapján blueprint entity nem kerül bele a a Grids-be, csak lockolja azt
    public void AddBlueprint(int x, int z, BlueprintEntity blueprint)
    {
        if (blueprint is ILockGrid gridLocker)
        {
            LockEntityAction(gridLocker, blueprint, x, z, AddEntityLock);
        }

        gridEvent.InvokeEntityAdded(blueprint);
    }

    //Ez kell mert jelenlegi logika alapján blueprint entity nem kerül bele a a Grids-be, csak lockolja azt
    public void RemoveBlueprint(BlueprintEntity blueprint)
    {
        if (blueprint is ILockGrid gridLocker)
        {
            int x = blueprint.Position.x;
            int z = blueprint.Position.y;
            LockEntityAction(gridLocker, blueprint, blueprint.Position.x, blueprint.Position.y, RemoveEntityLock);
        }

        gridEvent.InvokeEntityRemoved(blueprint);
    }

    public void ForceRemoveEntitiesInArea(int x, int z, int width, int height)
    {
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                int currentX = x + i;
                int currentZ = z + j;
                if (currentX < Width && currentZ < Height)
                {
                    int index = currentX + currentZ * Width;
                    int entityID = grids[index].GridEntityID;
                    if (entityID != -1 && entities.TryGetValue(entityID, out IGridEntity entity))
                    {
                        RemoveEntity(entity);
                    }
                }
            }
        }
    }

    public string ToString(int x, int z)
    {
        //GridNodeData node = grids[x + z * Width];
        GridNodeData node = GetNode(x, z);
        string entityString = "Empty";

        if (node.GridEntityID != -1 && entities.TryGetValue(node.GridEntityID, out IGridEntity entity))
        {
            entityString = entity.ToString();
        }

        return $"X: {x}, Z: {z}, Biome Name: {biomeList[node.BiomeIndex].BiomeName}, Entity: {entityString}, OwnerID: {node.OwnerID}, IsWalkable: {IsGridWalkable(x,z)}";
    }

    private void FillGrid()
    {
        int totalLength = Width * Height;
        for (int i = 0; i < totalLength; i++)
        {
            grids[i] = new GridNodeData { BiomeIndex = 0, IsWalkable = true, GridEntityID = -1, OwnerID = 0, Locks = 0, TerritoryInfluence = 0 };
        }
    }
}
