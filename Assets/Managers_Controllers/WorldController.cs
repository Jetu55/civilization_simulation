using System.Collections.Generic;
using System;
using UnityEngine;

public class WorldController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] List<BiomeDataSO> biomeList;
    [SerializeField] ResourceVisualizer resourceVisualizer;
    [SerializeField] ProceduralGridVisualizer gridVisualizer;

    [Header("World Parameters")]
    [SerializeField] int worldWidth;
    [SerializeField] int worldHeight;
    [SerializeField] int chunkSize;
    [SerializeField] int gridSize;
    public int GridSize => gridSize;

    GridEvents gridEvents;
    public GridSystem GridSystem { get; private set; }
    GridGenerator gridGenerator;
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
        
    }

    void Start()
    {
        float time = Time.realtimeSinceStartup;
        gridGenerator.GenerateBiomes(GridSystem);

        gridVisualizer.Init(GridSystem, biomeList);

        BoxCollider collider = gameObject.AddComponent<BoxCollider>();
        collider.size = new Vector3(worldWidth * gridSize, 1f, worldHeight * gridSize);
        collider.center = new Vector3(worldWidth * gridSize / 2f, -0.5f, worldHeight * gridSize / 2f);

        Debug.Log("Finalization time: " + (Time.realtimeSinceStartup - time));
    }
}
