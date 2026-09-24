using System.Collections.Generic;
using UnityEngine;
using System;
using Random = UnityEngine.Random;

public class CivilizationManager : ValidatedMonoBehaviour
{
    [SerializeField] private int initialPopulation;
    [Inject] TerritoryVisualizer territoryVisualizer;

    [SerializeField] private List<BuildingDataSO> defaultBuildingsList;

    [SerializeField] private int civilizationCount;

    [SerializeField] private bool startWithMaxResources;

    private readonly List<Civilization> civilizations = new List<Civilization>();
    private readonly GlobalCivilizationEvents civEvents = new GlobalCivilizationEvents();
    private readonly ByteIDProvider idProvider = new ByteIDProvider();

    private GridSystem gridSystem;
    [Inject] GridEvents gridEvents;
    private float gridSize;
    private SpatialEntityRegistry entityRegistry;
    private IPathFinding pathFinding;
    [Inject] ILogger logger;
    private Transform civParentHolder;
    private List<CitizenRaceSO> citizenRaceList;
    public List<Civilization> Civilizations => civilizations;

    CivilizationFactory factory;

    public void Init(GridSystem gridSystem, float gridSize,
        SpatialEntityRegistry entityRegistry, IPathFinding pathFinding, Transform civParentHolder,
        List<CitizenRaceSO> citizenRaceList)
    {
        this.gridSystem = gridSystem ?? throw new ArgumentNullException(nameof(gridSystem));
        this.entityRegistry = entityRegistry ?? throw new ArgumentNullException(nameof(entityRegistry));
        this.pathFinding = pathFinding ?? throw new ArgumentNullException(nameof(pathFinding));
        this.civParentHolder = civParentHolder != null ? civParentHolder : throw new ArgumentNullException(nameof(civParentHolder));
        this.citizenRaceList = citizenRaceList ?? throw new ArgumentNullException(nameof(citizenRaceList));

        this.gridSize = gridSize;

        territoryVisualizer.Init(gridSystem, gridSize);

        factory = new CivilizationFactory(Civilizations, defaultBuildingsList, civEvents, entityRegistry);
    }

    private void Start()
    {
        //lefoglaljuk a neutrális ID-t, hogy a többi civ ne kaphassa meg
        idProvider.TryGetID(out byte _);

        for (int i = 0; i < civilizationCount; i++)
        {
            CreateCivilization();
        }
    }

    private void OnDestroy()
    {
        foreach (Civilization civ in civilizations)
        {
            civ.Dispose();
        }
    }

    void Update()
    {
        for (int i = 0; i < civilizations.Count; i++)
        {
            using(PerformanceLogger.Sample("CivilizationManager.Citizen.Update")) civilizations[i].CitizenManager.UpdateCitizens();

            using (PerformanceLogger.Sample("CivilizationManager.Civilizatoin.Update")) civilizations[i].UpdateCivilization();
        }
    }

    private void CreateCivilization()
    {
        if(!idProvider.TryGetID(out byte ID))
        {
            Debug.LogWarning("Maximum number of civilizations reached, no more IDs available.");
            return;
        }
        int randomIndex = Random.Range(0, citizenRaceList.Count);
        LocalCivilizationEvents localCivEvents = new LocalCivilizationEvents();
        BuildingRegistry buildingRegistry = new BuildingRegistry(defaultBuildingsList, localCivEvents);
        Civilization civ = new Civilization(ID, citizenRaceList[randomIndex], gridSystem, entityRegistry, gridSize, gridEvents, pathFinding, buildingRegistry, territoryVisualizer, initialPopulation, localCivEvents, logger, citizenRaceList[randomIndex].BaseNeedsSO, startWithMaxResources, factory);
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
