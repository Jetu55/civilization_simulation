using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class ResourceVisualizer : MonoBehaviour
{
    [Inject] GridEvents gridEvents;
    [Inject] GameEvents gameEvents;
    private float gridSize;
    private int chunkSize;
    private int chunksCountX;
    private int chunksCountZ;

    private ResourceChunk[,] chunks;

    private readonly Dictionary<IGridEntity, EntityVisualData> entityVisualMapping = new Dictionary<IGridEntity, EntityVisualData>();

    CameraPosition camPos;

    private struct EntityVisualData
    {
        public int ChunkX;
        public int ChunkZ;
        public PrefabLODGroup LodGroup;
        public int Index;
    }

    public void Init(int worldWidth, int worldHeight, int chunkSize, float gridSize)
    {
        this.gridSize = gridSize;
        this.chunkSize = chunkSize;

        chunksCountX = Mathf.CeilToInt((float)worldWidth / chunkSize);
        chunksCountZ = Mathf.CeilToInt((float)worldHeight / chunkSize);
        chunks = new ResourceChunk[chunksCountX, chunksCountZ];

        // Létrehozzuk a chunkokat a saját világméretű Bounding Box-ukkal
        for (int x = 0; x < chunksCountX; x++)
        {
            for (int z = 0; z < chunksCountZ; z++)
            {
                // Chunk közepe világkoordinátákban
                Vector3 center = new Vector3(
                    (x * chunkSize + chunkSize * 0.5f) * gridSize,
                    15f, // A fák magasságát lefedő vertikális közép
                    (z * chunkSize + chunkSize * 0.5f) * gridSize
                );

                // Chunk mérete (a magasság bőkezű 50m, hogy a dombokon lévő fák se essenek ki)
                Vector3 size = new Vector3(chunkSize * gridSize, 50f, chunkSize * gridSize)/1.1f;

                chunks[x, z] = new ResourceChunk(center, size, camPos, gameEvents);
            }
        }

        gridEvents.OnEntityAdded += HandleEntityAdded;
        gridEvents.OnEntityRemoved += HandleEntityRemoved;
        gameEvents.CameraHeightChanged += OnCameraHeightChanged;
    }

    private void HandleEntityAdded(IGridEntity entity)
    {
        if (entity is ResourceEntity resource)
        {
            PrefabLODGroup lodGroup = resource.ResourceData.LodGroup;

            // O(1) matematikai leképezés: melyik chunkban van az entitás?
            int chunkX = Mathf.Clamp(entity.Position.x / chunkSize, 0, chunksCountX - 1);
            int chunkZ = Mathf.Clamp(entity.Position.y / chunkSize, 0, chunksCountZ - 1);

            Vector3 position = new Vector3(
                entity.Position.x * gridSize + (0.5f + Random.Range(-0.15f, 0.15f)) * gridSize,
                0,
                entity.Position.y * gridSize + (0.5f + Random.Range(-0.15f, 0.15f)) * gridSize);

            Quaternion rotation = Quaternion.Euler(Random.Range(-5f, 5f), Random.Range(0f, 360f), 0);
            Vector3 scale = Vector3.one * Random.Range(0.2f, 0.4f);
            Matrix4x4 matrix = Matrix4x4.TRS(position, rotation, scale);

            int assignedIndex = chunks[chunkX, chunkZ].AddInstance(lodGroup, entity, matrix);

            entityVisualMapping[entity] = new EntityVisualData
            {
                ChunkX = chunkX,
                ChunkZ = chunkZ,
                LodGroup = lodGroup,
                Index = assignedIndex
            };
        }
    }

    private void HandleEntityRemoved(IGridEntity entity)
    {
        if (entityVisualMapping.TryGetValue(entity, out EntityVisualData data))
        {
            IGridEntity movedEntity = chunks[data.ChunkX, data.ChunkZ].RemoveInstance(data.LodGroup, data.Index);

            // Ha a swap-back miatt valaki átkerült a felszabadult indexre
            if (movedEntity != null && entityVisualMapping.TryGetValue(movedEntity, out EntityVisualData movedData))
            {
                movedData.Index = data.Index;
                entityVisualMapping[movedEntity] = movedData;
            }

            entityVisualMapping.Remove(entity);
        }
    }

    private void Update()
    {
        if (chunks == null) return;
        //if (camPos == CameraPosition.FAR) return;

        for (int x = 0; x < chunksCountX; x++)
        {
            for (int z = 0; z < chunksCountZ; z++)
            {
                chunks[x, z].Draw();
            }
        }
    }

    private void OnDestroy()
    {
        if (gridEvents != null)
        {
            gridEvents.OnEntityAdded -= HandleEntityAdded;
            gridEvents.OnEntityRemoved -= HandleEntityRemoved;
        }

        if (chunks != null)
        {
            for (int x = 0; x < chunksCountX; x++)
            {
                for (int z = 0; z < chunksCountZ; z++)
                {
                    chunks[x, z]?.Dispose();
                }
            }
        }
        entityVisualMapping.Clear();
    }

    void OnCameraHeightChanged(CameraPosition cameraPosition) => camPos = cameraPosition;
}

public readonly struct PrefabLODGroup
{
    public readonly MeshRenderer LOD1;
    public readonly MeshRenderer LOD2;
    public readonly MeshRenderer LOD3;

    public PrefabLODGroup(MeshRenderer prefabLOD1, MeshRenderer prefabLOD2 = null, MeshRenderer prefabLOD3 = null)
    {
        LOD1 = prefabLOD1 != null ? prefabLOD1 : throw new ArgumentNullException($"[PrefabLODGroup] LOD1 is null on {prefabLOD1.gameObject.name}");
        LOD2 = prefabLOD2 != null ? prefabLOD2 : prefabLOD1;
        LOD3 = prefabLOD3 != null ? prefabLOD3 : prefabLOD2 != null ? prefabLOD2 : prefabLOD1;
    }

    public MeshRenderer GetLOD(CameraPosition camPos)
    {
        return camPos switch
        {
            CameraPosition.CLOSE => LOD1,
            CameraPosition.MEDIUM => LOD2,
            _ => LOD3
        };
    }
}