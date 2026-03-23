using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Civilization
{
    public CivilizationData Data { get; private set; }
    public CitizenManager Citizens { get; set; }

    public BuildingManager Buildings { get; set; }

    //public WildlifeManager Wildlife { get; set; }

    public Civilization(byte id, CitizenRaceSO citizenRaceSO, GridSystem gridSystem,
        SpatialEntityRegistry entityRegistry, float gridSize, GridEvents gridEvents,
        IPathFinding pathFinding, BuildingRegistry buildingRegistry)
    {
        Data = new CivilizationData(Color.red, id, citizenRaceSO);
        Citizens = new CitizenManager(gridSystem, entityRegistry, gridSize, gridEvents, pathFinding, id);
        Buildings = new BuildingManager(gridSystem, entityRegistry, id, buildingRegistry);
    }

    public void Destroy()
    {
        Buildings.Destroy();
    }
}
