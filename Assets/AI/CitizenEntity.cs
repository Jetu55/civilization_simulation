using System.Collections.Generic;
using System;
using UnityEngine;
using System.Linq;

public class CitizenEntity : IStoreMerged
{
    private readonly CitizenStats stats;
    private readonly CivilizationBonuses civBonuses;
    private readonly LocalCivilizationEvents civEvents;
    public CitizenRaceSO Race { get; private set; }

    public GameObject VisualPrefab { get; private set; }

    public Vector3 WorldPosition { get; set; }

    public Vector2Int GridPosition => new Vector2Int(Mathf.FloorToInt(WorldPosition.x), Mathf.FloorToInt(WorldPosition.z));

    public Vector3 TargetWorldPosition { get; set; }

    public IGridEntity TargetEntity { get; set; }

    public CitizenState State { get; set; } = CitizenState.Idle;

    public ICitizenTask CurrentTask { get; set; }

    public List<Vector3> Path { get; private set; } = new List<Vector3>(64);

    public int CurrentPathIndex { get; set; } = 0;

    //private bool HasActivePath => CurrentPathIndex >= 0 && CurrentPathIndex < Path.Count && Path.Count != 0;

    private bool HasActivePath => Path.Count != 0 && CurrentPathIndex < Path.Count;

    public bool HasReachedTarget => CurrentPathIndex == Path.Count-1;

    public Dictionary<ResourceGroup, float> StoredResources { get; private set; } = new Dictionary<ResourceGroup, float>();

    public float RemainingCarryCapacity => MaximumCarriedResourceAmount - CurrentCapacity;

    public float CurrentCapacity => StoredResources.Values.Sum();

    public float MaximumCarriedResourceAmount => stats.ResourceCapacity * civBonuses.bonus.BonusCarryCapacityMultiplier;

    public float ResourceGatherSpeed => stats.ResourceGatherSpeedMultiplier * civBonuses.bonus.GatherSpeedMultiplier * Time.deltaTime;

    public float ConstructionSpeed => stats.ConstructionSpeed * civBonuses.bonus.ConstructionSpeedMultiplier * Time.deltaTime;

    public float Hunger => stats.Hunger;

    public float HungerRate => stats.HungerRatePerSec * Time.deltaTime;
    public float DMGRateForStarving => stats.DMGPerSecForStarving * Time.deltaTime;
    public byte OwnerID { get; set; }
    private bool isDead = false;

    //ebbe majd bele kéne valahogy gyömöszölni a MoveAlongoPatht
    public void UpdateCitizen(CitizenTaskContext context)
    {
        if (stats.HP <= 0) return;
        if(CurrentTask != null)
        {
            CurrentTask.UpdateTask(this, context);
            if (CurrentTask.IsCompleted)
            {
                CurrentTask = null;
                State = CitizenState.Idle;
            }
        }

        if (stats.DoHunger(HungerRate))
        {
            TakeDMG(DMGRateForStarving);
        }

        //WriteCitizenStats();
    }

    public void MoveAlongPath()
    {
        WorldPosition = Vector3.MoveTowards(
            WorldPosition,
            TargetWorldPosition,
            stats.MovementSpeed * Time.deltaTime
        );

        if ((WorldPosition - TargetWorldPosition).sqrMagnitude < 0.01f)
        {
            WorldPosition = TargetWorldPosition;

            CurrentPathIndex++;

            if (HasActivePath)
            {
                Vector3 v = Path[CurrentPathIndex];
                TargetWorldPosition = new Vector3(v.x+0.5f, 0, v.z+0.5f);
            }
            else
            {
                Path.Clear();
                CurrentPathIndex = 0;
            }
        }
    }

    public void PathChanged()
    {
        CurrentPathIndex = 0;
    }

    public CitizenEntity(CitizenRaceSO race, CivilizationBonuses civBonuses, LocalCivilizationEvents civEvents, Vector3 startPos, byte ownerID)
    {
        if (race == null) throw new ArgumentNullException(nameof(race));
        if (civBonuses == null) throw new ArgumentNullException(nameof(civBonuses));
        if (civEvents == null) throw new ArgumentNullException(nameof(civEvents));

        Race = race;
        VisualPrefab = race.GetPrefab();
        WorldPosition = startPos;
        TargetWorldPosition = startPos;
        OwnerID = ownerID;
        this.civBonuses = civBonuses;
        this.civEvents = civEvents;

        State = CitizenState.Idle;

        stats = new CitizenStats(race.stats);
        civEvents.Citizen.InvokeCitizenAdded(this);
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

    private void CitizenDied()
    {
        if (CurrentTask != null) CurrentTask.Cancel();
        civEvents.Citizen.InvokeCitizenRemoved(this);
        isDead = true;
    }

    private void TakeDMG(float amount)
    {
        if (stats.RemoveHP(amount))
        {
            CitizenDied();
        }
    }

    public void WriteCitizenStats()
    {
        Debug.Log(stats.WriteStats());
    }
}
