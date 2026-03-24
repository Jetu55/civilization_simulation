using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Random = UnityEngine.Random;

public class CivilizationManager : MonoBehaviour
{
    [SerializeField] private CitizenRaceSO race;
    [SerializeField] private int initialPopulation;

    [SerializeField] private BuildingVisualizer buildingVisualizer;
    [SerializeField] private BuildingDataSO buildingData;

    [SerializeField] private List<BuildingDataSO> defaultBuildingsList;

    [SerializeField] private int civilizationCount;

    private List<Civilization> civilizations = new List<Civilization>();
    private CivilizationEvents civEvents = new CivilizationEvents();
    private ByteIDProvider idProvider = new ByteIDProvider();

    private GridSystem gridSystem;
    private GridEvents gridEvents;
    private float gridSize;
    private SpatialEntityRegistry entityRegistry;
    private IPathFinding pathFinding;

    public List<Civilization> Civilizations => civilizations;

    public void Init(GridSystem gridSystem, GridEvents gridEvents, float gridSize,
        SpatialEntityRegistry entityRegistry, IPathFinding pathFinding)
    {
        if (gridSystem == null) throw new ArgumentNullException(nameof(gridSystem));
        if (gridEvents == null) throw new ArgumentNullException(nameof(gridEvents));
        if (entityRegistry == null) throw new ArgumentNullException(nameof(entityRegistry));
        if (pathFinding == null) throw new ArgumentNullException(nameof(pathFinding));

        this.gridSystem = gridSystem;
        this.gridEvents = gridEvents;
        this.gridSize = gridSize;
        this.entityRegistry = entityRegistry;
        this.pathFinding = pathFinding;

        buildingVisualizer.Init(gridEvents, gridSize);
        //civEvents.OnSettlementFounded += OnSettlementFounded;

        //lefoglaljuk a neutrális ID-t, hogy a többi civ ne kaphassa meg
        byte id;
        idProvider.TryGetID(out id);

        for (int i = 0; i < civilizationCount; i++)
        {
            CreateCivilization();
        }
    }

    private void OnDestroy()
    {
        foreach (Civilization civ in civilizations)
        {
            civ.Destroy();
        }
        //civEvents.OnSettlementFounded -= OnSettlementFounded;
    }

    // Update is called once per frame
    void Update()
    {
        foreach (Civilization civilization in civilizations)
        {
            //call faction.Update
            civilization.Citizens.UpdateCitizens();
        }
    }

    /*
    private void OnSettlementFounded(List<CitizenEntity> list)
    {
        byte id = idProvider.GetID();
        if(id != 0)
        {
            Civilization civilization = new Civilization(id, race, gridSystem, entityRegistry, gridSize, gridEvents, pathFinding);
            civilizations.Add(civilization);
            civilization.Citizens.AddCitizens(list);
        }
    }
    */
    private void SpawnInitialPopulation(Vector2Int position, Civilization civilization)
    {
        if (civilization.Data == null)
        {
            Debug.LogError("Civilization Data");
            return;
        }
        if (civilization.Data.RaceSO == null)
        {
            Debug.LogError("RaceSO is null!");
            return;
        }
        for (int i = 0; i < initialPopulation; i++)
        {
            Vector3 spawnPos = new Vector3(position.x + Random.Range(-25f, 25f), 0f, position.y + Random.Range(-25f, 25f));
            CitizenEntity newCitizen = new CitizenEntity(civilization.Data.RaceSO, spawnPos, 0);
            civilization.Citizens.AddCitizen(newCitizen);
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
        BuildingRegistry buildingRegistry = new BuildingRegistry(defaultBuildingsList, civEvents);
        Civilization civ = new Civilization(ID, race, gridSystem, entityRegistry, gridSize, gridEvents, pathFinding, buildingRegistry);

        BuildingEntity building = new BuildingEntity(buildingData, new Vector2Int(Random.Range(50, gridSystem.Width - 50), Random.Range(50, gridSystem.Height - 50)), civ.Data.ID);
        gridEvents.InvokeEntityAdded(building);

        civilizations.Add(civ);

        SpawnInitialPopulation(building.Position, civ);
    }
}
