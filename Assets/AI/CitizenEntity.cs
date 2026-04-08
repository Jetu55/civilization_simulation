using System.Collections.Generic;
using System;
using UnityEngine;
using System.Linq;

public class CitizenEntity : IStoreMerged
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

    public Dictionary<ResourceGroup, float> StoredResources { get; private set; } = new Dictionary<ResourceGroup, float>();

    public float RemainingCarryCapacity => MaximumCarriedResourceAmount - CurrentCapacity;

    public float CurrentCapacity => StoredResources.Values.Sum();

    public float MaximumCarriedResourceAmount { get; private set; } = 10;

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
    public float AddResource(ResourceGroup group, float amount)
    {
        if (StoredResources.ContainsKey(group))
        {
            StoredResources[group] += amount;
        }
        else
        {
            StoredResources[group] = amount;
        }
        return amount;
    }
    public float RemoveResource(ResourceGroup group, float amount)
    {
        float removedAmount = 0;
        if (StoredResources.ContainsKey(group))
        {
            removedAmount = Mathf.Max(0, StoredResources[group] - amount);
            StoredResources[group] = removedAmount;
            //Kis memória spórólás
            if (StoredResources[group] <= 0)
            {
                StoredResources.Remove(group);
            }
        }
        return removedAmount;
    }
}
