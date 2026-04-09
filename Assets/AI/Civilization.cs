using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class Civilization : IDisposable
{
    public CivilizationData Data { get; private set; }
    public CitizenManager Citizens { get; set; }
    public TaskManager TaskManager { get; private set; }
    public BuildingManager Buildings { get; set; }
    public ResourceManager ResourceManager { get; set; }
    public LocalCivilizationEvents LocalEvents { get; private set; }

    public Civilization(byte id, CitizenRaceSO citizenRaceSO, GridSystem gridSystem,
        SpatialEntityRegistry entityRegistry, float gridSize, GridEvents gridEvents,
        IPathFinding pathFinding, BuildingRegistry buildingRegistry, TerritoryVisualizer territoryVisualizer, float initialPopulation,
        LocalCivilizationEvents localCivEvents)
    {
        TaskManager = new TaskManager();
        CivilizationContext civContext = new CivilizationContext(Color.red, id, citizenRaceSO, gridSystem, entityRegistry, gridEvents, pathFinding, localCivEvents, TaskManager, TaskManager);
        
        Data = new CivilizationData(Color.red, id, citizenRaceSO);
        Citizens = new CitizenManager(civContext);
        ResourceManager = new ResourceManager(id, localCivEvents);
        Buildings = new BuildingManager(gridSystem, entityRegistry, id, buildingRegistry, territoryVisualizer, Data.CivColor, localCivEvents);
        LocalEvents = localCivEvents;

        Vector2Int startPos = new Vector2Int(50, 50);
        //Vector2Int startPos = new Vector2Int(Random.Range(50, gridSystem.Width - 50), Random.Range(50, gridSystem.Height - 50));
        //Buildings.PlaceBuilding(BuildingType.MainBuilding, startPos);
        
        int attempts = 0;
        while (!Buildings.PlaceBuilding(BuildingType.MainBuilding, startPos) && attempts < 1000)
        {
            startPos = new Vector2Int(50, 50);
            //startPos = new Vector2Int(Random.Range(50, gridSystem.Width - 50), Random.Range(50, gridSystem.Height - 50));
            attempts++;
        }

        SpawnInitialPopulation(startPos, this, initialPopulation);
    }

    public void Dispose()
    {
        Buildings.Destroy();
        ResourceManager.Dispose();
    }

    private void SpawnInitialPopulation(Vector2Int position, Civilization civilization, float initialPopulation)
    {
        if (civilization.Data == null)
        {
            Debug.LogError("Civilization Data is null");
            return;
        }
        if (civilization.Data.RaceSO == null)
        {
            Debug.LogError("RaceSO is null");
            return;
        }
        for (int i = 0; i < initialPopulation; i++)
        {
            Vector3 spawnPos = new Vector3(position.x + Random.Range(-25f, 25f), 0f, position.y + Random.Range(-25f, 25f));
            CitizenEntity newCitizen = new CitizenEntity(civilization.Data.RaceSO, spawnPos, 0);
            civilization.Citizens.AddCitizen(newCitizen);
        }
    }
}
