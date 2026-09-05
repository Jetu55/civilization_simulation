using System.Collections.Generic;
using UnityEngine;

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
        public GameObject Prefab;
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
                Vector3 size = new Vector3(chunkSize * gridSize, 50f, chunkSize * gridSize);

                chunks[x, z] = new ResourceChunk(center, size);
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
            GameObject prefab = resource.ResourceData.GetPrefab();
            if (prefab == null) return;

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

            int assignedIndex = chunks[chunkX, chunkZ].AddInstance(prefab, entity, matrix);

            entityVisualMapping[entity] = new EntityVisualData
            {
                ChunkX = chunkX,
                ChunkZ = chunkZ,
                Prefab = prefab,
                Index = assignedIndex
            };
        }
    }

    private void HandleEntityRemoved(IGridEntity entity)
    {
        if (entityVisualMapping.TryGetValue(entity, out EntityVisualData data))
        {
            IGridEntity movedEntity = chunks[data.ChunkX, data.ChunkZ].RemoveInstance(data.Prefab, data.Index);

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
        if (camPos == CameraPosition.FAR) return;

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