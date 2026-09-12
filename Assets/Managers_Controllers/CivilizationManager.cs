using System.Collections.Generic;
using UnityEngine;
using System;
using Unity.Profiling;

public class CivilizationManager : ValidatedMonoBehaviour
{
    [SerializeField] private CitizenRaceSO race;
    [SerializeField] private int initialPopulation;
    [Inject] TerritoryVisualizer territoryVisualizer;

    [SerializeField] private List<BuildingDataSO> defaultBuildingsList;

    [SerializeField] private int civilizationCount;
    [SerializeField] private CivilizationBaseNeedsSO civBaseNeedsSO;

    [SerializeField] private bool startWithMaxResources;

    private List<Civilization> civilizations = new List<Civilization>();
    private GlobalCivilizationEvents civEvents = new GlobalCivilizationEvents();
    private ByteIDProvider idProvider = new ByteIDProvider();

    private GridSystem gridSystem;
    [Inject] GridEvents gridEvents;
    private float gridSize;
    private SpatialEntityRegistry entityRegistry;
    private IPathFinding pathFinding;
    [Inject] ILogger logger;
    private Transform civParentHolder;

    //Ez nekem gyanús hogy GC
    public List<Civilization> Civilizations => civilizations;

    public void Init(GridSystem gridSystem, float gridSize,
        SpatialEntityRegistry entityRegistry, IPathFinding pathFinding, Transform civParentHolder)
    {
        if (gridSystem == null) throw new ArgumentNullException(nameof(gridSystem));
        if (entityRegistry == null) throw new ArgumentNullException(nameof(entityRegistry));
        if (pathFinding == null) throw new ArgumentNullException(nameof(pathFinding));
        if (civParentHolder == null) throw new ArgumentNullException(nameof(civParentHolder));

        this.gridSystem = gridSystem;
        this.gridSize = gridSize;
        this.entityRegistry = entityRegistry;
        this.pathFinding = pathFinding;
        this.civParentHolder = civParentHolder;

        territoryVisualizer.Init(gridSystem, gridSize);
        //civEvents.OnSettlementFounded += OnSettlementFounded;
    }

    private void Start()
    {
        //lefoglaljuk a neutrális ID-t, hogy a többi civ ne kaphassa meg
        byte id;
        idProvider.TryGetID(out id);

        for (int i = 0; i < civilizationCount; i++)
        {
            CreateCivilization();
        }

        for (int i = 0; i < civilizationCount; i++)
        {
            
            //civilizations[0].Buildings.PlaceBuilding(BuildingType.SettlementBuilding, new Vector2Int(25, 75));
            //civilizations[0].Buildings.PlaceBuilding(BuildingType.SettlementBuilding, new Vector2Int(90, 110));
            //civilizations[0].Buildings.PlaceBuilding(BuildingType.SettlementBuilding, new Vector2Int(100, 110));
        }
    }

    private void OnDestroy()
    {
        foreach (Civilization civ in civilizations)
        {
            civ.Dispose();
        }
        //civEvents.OnSettlementFounded -= OnSettlementFounded;
    }

    static readonly ProfilerMarker CitizenMarker = new ProfilerMarker("CitizenManager.Update ----");

    static readonly ProfilerMarker CivilizationMarker = new ProfilerMarker("CivilizationManager.Update ----");

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < civilizations.Count; i++)
        {
            //call faction.Update
            using(CitizenMarker.Auto()) civilizations[i].CitizenManager.UpdateCitizens();

            using (CivilizationMarker.Auto()) civilizations[i].UpdateCivilization();

            //if(i % 3 == Time.frameCount % 3)
            //{

            //}
            //if (Time.frameCount % 1000 == 0) civilization.Buildings.TestRemoveBuilding();
        }
    }

    private void CreateCivilization()
    {
        byte ID;
        if(!idProvider.TryGetID(out ID))
        {
            Debug.LogWarning("Maximum number of civilizations reached, no more IDs available.");
            return;
        }
        LocalCivilizationEvents localCivEvents = new LocalCivilizationEvents();
        BuildingRegistry buildingRegistry = new BuildingRegistry(defaultBuildingsList, localCivEvents);
        Civilization civ = new Civilization(ID, race, gridSystem, entityRegistry, gridSize, gridEvents, pathFinding, buildingRegistry, territoryVisualizer, initialPopulation, localCivEvents, logger, civBaseNeedsSO, startWithMaxResources);
        civilizations.Add(civ);
    }

    [ContextMenu("Print 1. Civs RM Log")]
    private void TESTPrintRMLog()
    {
        civilizations[0].ResourceManager.TESTLog();
    }

    [ContextMenu("Print 1. Civs 1. CitizenStats")]
    private void TESTPrintCitizenStats()
    {
        civilizations[0].CitizenManager.Citizens[0].WriteCitizenStats();
    }
}
