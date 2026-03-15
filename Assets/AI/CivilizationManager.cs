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

    private List<Civilization> civilizations = new List<Civilization>();
    private CivilizationEvents civEvents = new CivilizationEvents();
    private AIIDProvider idProvider = new AIIDProvider();

    private GridSystem gridSystem;
    private GridEvents gridEvents;
    private float gridSize;
    private SpatialEntityRegistry entityRegistry;
    private IPathFinding pathFinding;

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
    }

    void Start()
    {
        civEvents.OnSettlementFounded += OnSettlementFounded;
        civilizations.Add(new Civilization(idProvider.GetID(), race, gridSystem, entityRegistry, gridSize, gridEvents, pathFinding));
        //TODO add starting citizens to this

        SpawnInitialPopulation();

    }

    private void OnDestroy()
    {
        civEvents.OnSettlementFounded -= OnSettlementFounded;
    }

    // Update is called once per frame
    void Update()
    {
        foreach (Civilization civilization in civilizations)
        {
            //call faction.Update
        }
    }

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
    private void SpawnInitialPopulation()
    {
        for (int i = 0; i < initialPopulation; i++)
        {
            Vector3 spawnPos = new Vector3(200f + Random.Range(-25f, 25f), 0f, 200f + Random.Range(-25f, 25f));
            CitizenEntity newCitizen = new CitizenEntity(race, spawnPos, 0);
            civilizations[0].Citizens.AddCitizen(newCitizen);
        }
    }
}
