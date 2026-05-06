using System.Collections.Generic;
using System;
using UnityEngine;

public class WorldController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] GameObject chunkPrefab;
    [SerializeField] List<BiomeDataSO> biomeList;
    [SerializeField] Transform chunkHolder;
    [SerializeField] ResourceVisualizer resourceVisualizer;
    [SerializeField] Texture2D heightMap;

    [Header("World Parameters")]
    [SerializeField] int worldWidth;
    [SerializeField] int worldHeight;
    [SerializeField] int chunkSize;
    [SerializeField] int gridSize;
    [SerializeField] bool useHeightMap;
    public int GridSize => gridSize;

    GridEvents gridEvents;
    public GridSystem GridSystem { get; private set; }
    GridGenerator gridGenerator;
    List<ChunkVisualizer> chunkVisualizers = new List<ChunkVisualizer>();
    ILogger logger;

    //Called by GameManager in Awake
    public void Init(ILogger logger, GridEvents gridEvents) //Basically awake
    {
        if (logger == null) throw new ArgumentNullException(nameof(logger));
        this.logger = logger;
        this.gridEvents = gridEvents;
        GridSystem = new GridSystem(worldWidth, worldHeight, gridEvents, GridSize, logger, biomeList);
        gridGenerator = new GridGenerator(biomeList);
        resourceVisualizer.Init(gridEvents, GridSize);
    }
    void OnDestroy()
    {
        GridSystem.Dispose();
    }

    void Start()
    {
        float time = Time.realtimeSinceStartup;
        gridGenerator.GenerateBiomes(GridSystem, gridEvents);
        if (chunkPrefab == null) throw new ArgumentNullException(nameof(chunkPrefab));

        BuildChunks();
        Debug.Log("Finalization time: " + (Time.realtimeSinceStartup - time));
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
                chunkVisualizers.Add(chunkVisualizer);
            }
        }

        BoxCollider collider = chunkHolder.gameObject.AddComponent<BoxCollider>();
        collider.size = new Vector3(worldWidth * gridSize, 1f, worldHeight * gridSize);
        collider.center = new Vector3(worldWidth * gridSize / 2f, -0.5f, worldHeight * gridSize / 2f);
        collider.enabled = true;
    }
}