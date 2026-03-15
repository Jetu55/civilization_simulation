using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Civilization
{
    public CivilizationData civilizationData;
    public CitizenManager Citizens { get; set; }
    public List<BuildingEntity> Buildings { get; private set; } = new List<BuildingEntity>();

    //public BuildingSystem Buildings { get; set; }

    //public WildlifeManager Wildlife { get; set; }

    public Civilization(byte id, CitizenRaceSO citizenRaceSO, GridSystem gridSystem,
        SpatialEntityRegistry entityRegistry, float gridSize, GridEvents gridEvents,
        IPathFinding pathFinding)
    {
        CivilizationData divData = new CivilizationData(Color.red, id, citizenRaceSO);
        Citizens = new CitizenManager(gridSystem, entityRegistry, gridSize, gridEvents, pathFinding);
    }
    public void AddBuilding(BuildingEntity building)
    {
        Buildings.Add(building);
    }

    public void RemoveBuilding(BuildingEntity building)
    {
        Buildings.Remove(building);
    }
}
