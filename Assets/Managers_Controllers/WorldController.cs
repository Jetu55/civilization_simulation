using System.Collections.Generic;
using System;
using UnityEngine;

public class WorldController : ValidatedMonoBehaviour
{
    [Header("References")]
    [SerializeField] GameObject chunkPrefab;
    [SerializeField] Transform chunkHolder;
    [Inject] ResourceVisualizer resourceVisualizer;
    [SerializeField] Texture2D heightMap;

    [Header("World Parameters")]
    [SerializeField] int worldWidth;
    [SerializeField] int worldHeight;
    [SerializeField] int chunkSize;
    [SerializeField] int gridSize;
    [SerializeField] bool useHeightMap;
    [Range(0f, 10f)]
    [SerializeField] float resourceNumberMulitplier;
    public int GridSize => gridSize;

    [Inject] GridEvents gridEvents;
    public GridSystem GridSystem { get; private set; }
    [Inject] ILogger logger;

    List<BiomeDataSO> biomeList;

    //Called by GameManager in Awake
    public void Init(List<BiomeDataSO> biomeList)
    {
        this.biomeList = biomeList;
        GridSystem = new GridSystem(worldWidth, worldHeight, gridEvents, GridSize, logger, biomeList);
        resourceVisualizer.Init(worldWidth, worldHeight, chunkSize, GridSize);
    }
    void OnDestroy()
    {
        GridSystem.Dispose();
    }

    void Start()
    {
        GridGenerator.GenerateBiomes(biomeList, GridSystem, gridEvents, resourceNumberMulitplier);
        if (chunkPrefab == null) throw new ArgumentNullException(nameof(chunkPrefab));

        BuildChunks();
    }

    private void BuildChunks()
    {
        int width = worldWidth / chunkSize;
        int height = worldHeight / chunkSize;
        float[] heightArray = null;
        if(useHeightMap)
        {
            HeightMapConverter converter = new HeightMapConverter(heightMap, worldWidth, worldHeight);
            heightArray = converter.GetHeightArray();
        }

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                GameObject chunk = Instantiate(chunkPrefab);
                ChunkVisualizer chunkVisualizer = chunk.GetComponent<ChunkVisualizer>();
                chunkVisualizer.Init(GridSystem, gridEvents, chunkSize, chunkSize, GridSize, x * chunkSize, z * chunkSize, heightArray);
                chunk.transform.position = new Vector3(x * chunkSize * gridSize, 0, z * chunkSize * gridSize);
                chunk.transform.SetParent(chunkHolder);
            }
        }

        BoxCollider collider = chunkHolder.gameObject.AddComponent<BoxCollider>();
        collider.size = new Vector3(worldWidth * gridSize, 1f, worldHeight * gridSize);
        collider.center = new Vector3(worldWidth * gridSize / 2f, -0.5f, worldHeight * gridSize / 2f);
        collider.enabled = true;
    }
}