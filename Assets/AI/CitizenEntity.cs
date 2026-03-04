using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class CitizenEntity
{
    public CitizenRaceSO Race { get; private set; }

    public GameObject VisualPrefab { get; private set; }

    public Vector3 WorldPosition { get; set; }

    public Vector2Int GridPosition => new Vector2Int(Mathf.RoundToInt(WorldPosition.x), Mathf.RoundToInt(WorldPosition.z));

    public Vector3 TargetWorldPosition { get; set; }

    public bool IsMoving { get; set; }

    public CitizenEntity(CitizenRaceSO race, Vector3 startPos)
    {
        if (race == null) throw new ArgumentNullException(nameof(race));

        Race = race;
        VisualPrefab = race.GetPrefab();
        WorldPosition = startPos;
        TargetWorldPosition = startPos;
    }
}
