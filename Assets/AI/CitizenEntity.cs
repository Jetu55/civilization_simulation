using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class CitizenEntity
{
    public CitizenRaceSO Race { get; private set; }

    public GameObject VisualPrefab { get; private set; }

    public Vector3 WorldPosition { get; set; }

    public Vector2Int GridPosition => new Vector2Int(Mathf.FloorToInt(WorldPosition.x), Mathf.FloorToInt(WorldPosition.z));

    public Vector3 TargetWorldPosition { get; set; }

    public IGridEntity TargetEntity { get; set; }

    public CitizenState State { get; set; } = CitizenState.Idle;

    public CitizenTask Task { get; set; } = CitizenTask.None;

    public List<Vector3> Path { get; private set; } = new List<Vector3>(50);

    public int CurrentPathIndex { get; set; } = -1;

    public bool HasActivePath => CurrentPathIndex >= 0 && CurrentPathIndex < Path.Count;

    public float CarriedResourceAmount { get; set; } = 0;

    public float MaximumCarriedResourceAmount { get; set; } = 10;

    public byte OwnerID { get; set; }

    public CitizenEntity(CitizenRaceSO race, Vector3 startPos, byte ownerID)
    {
        if (race == null) throw new ArgumentNullException(nameof(race));

        Race = race;
        VisualPrefab = race.GetPrefab();
        WorldPosition = startPos;
        TargetWorldPosition = startPos;
        OwnerID = ownerID;
    }
}
