using System.Collections.Generic;
using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class CitizenEntity : IStoreMerged, ICombatant, IDisposable
{
    const float MIN_TO_SEC = 1f / 60f;
    const float STRENGTH_ACCUMULATION_TO_LEVEL_UP = 5f;
    const float AGILITY_ACCUMULATION_TO_LEVEL_UP = 5f;
    const float INTELLIGENCE_ACCUMULATION_TO_LEVEL_UP = 5f;
    const float TARGET_POSITION_RANDOMIZATION = 0.35f;

    private readonly CitizenStats stats;
    private readonly CivilizationCombinedBonus civCombinedBonuses;
    private readonly LocalCivilizationEvents localEvents;

    //Interface getters
    public float GetDamage => stats.DMG;
    public Vector3 GetPosition => WorldPosition;
    public Vector2Int GetGridPosition => GridPosition;
    public bool IsValid => !isDead;
    //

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

    public bool HasActivePath => Path.Count != 0 && CurrentPathIndex < Path.Count;

    public bool HasReachedTarget => CurrentPathIndex == Path.Count;

    public Dictionary<ResourceGroup, float> StoredResources { get; private set; } = new Dictionary<ResourceGroup, float>();

    public float RemainingCarryCapacity => MaximumCarriedResourceAmount - CurrentCapacity;

    public float CurrentCapacity { get; private set; }

    public float MaximumCarriedResourceAmount => stats.ResourceCapacity * civCombinedBonuses.CitizenBonus.Value.CarryCapacityMultiplier;

    public float ResourceGatherSpeed => stats.ResourceGatherSpeedMultiplier * civCombinedBonuses.CitizenBonus.Value.GatherSpeedMultiplier * Time.deltaTime;

    public float ConstructionSpeed => stats.ConstructionSpeed * civCombinedBonuses.CitizenBonus.Value.ConstructionSpeedMultiplier * Time.deltaTime;

    public float Hunger => stats.Hunger;
    public float GetHungerAmount => stats.MaximumHunger - stats.Hunger;

    public float HungerRatePerSec => stats.HungerRatePerSec;
    public float DMGPerSecForStarving => stats.DMGPerSecForStarving;
    public float Happiness => stats.Happiness;
    public byte OwnerID { get; set; }
    public IHealth GetHealth() => stats.HealthScript;

    private bool isDead = false;

    private float strengthAccumulation;
    private float agilityAccumulation;
    private float intelligenceAccumulation;

    private float biomeHappinessPerSec; //The happiness the biome - the citizen currently stands on - provides, can be - +
    float lastStatUpdateTime;

    #region Internal Task Assignment
    //EatTask
    private AutoTimedAction eatAction; //ez azért így van megcsinálva, hogy csak 10 secenként futhasson
    private void AssignEatTask()
    {
        EatFoodTask eatFood = new EatFoodTask();
        SetTask(eatFood);
    }
    //EatTask End

    //StoreTask
    AutoTimedAction storeAction;
    void AssignStoreTask()
    {
        StoreResourcesTask storeTask = new StoreResourcesTask();
        SetTask(storeTask);
    }
    //StoreTask End
    #endregion

    AutoTimedAction statUpdateAction;

    public void UpdateCitizen(CitizenTaskContext context)
    {
        if (isDead) return;
        //using (PerformanceLogger.Sample("CitizenEntity.UpdateTask"))
        {
            if (CurrentTask != null)
            {
                CurrentTask.UpdateTask(this, context);
                if (CurrentTask.IsCompleted)
                {
                    CurrentTask = null;
                    State = CitizenState.Idle;
                }
            }
        }

        //using (PerformanceLogger.Sample("CitizenEntity.UpdateStats"))
        {
            if (CurrentTask == null)
            {
                if (stats.Hunger < stats.MaximumHunger * 0.5)
                {
                    eatAction.Run();
                }
                if (StoredResources.Count > 0) storeAction.Run();
            }
        }

        statUpdateAction.Run();
    }

    public void MoveAlongPath(GridSystem gridSystem)
    {
        //using (PerformanceLogger.Sample("CitizenEntity.MoveAlongPath"))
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

                biomeHappinessPerSec = Race.GetBiomeHappiness(gridSystem.GetNode(GridPosition).BiomeIndex) * MIN_TO_SEC;

                if (HasActivePath)
                {
                    Vector3 v = Path[CurrentPathIndex];
                    float x = Random.Range(-TARGET_POSITION_RANDOMIZATION, TARGET_POSITION_RANDOMIZATION);
                    float z = Random.Range(-TARGET_POSITION_RANDOMIZATION, TARGET_POSITION_RANDOMIZATION);
                    TargetWorldPosition = new Vector3(v.x + 0.5f + x, 0, v.z + 0.5f + z);
                }
                else
                {
                    Path.Clear();
                    CurrentPathIndex = 0;
                }
            }
        }
    }

    public void PathChanged()
    {
        CurrentPathIndex = 0;
        if(Path.Count > 0)
        {
            Vector3 v = Path[0];
            TargetWorldPosition = new Vector3(v.x + 0.5f, 0, v.z + 0.5f);
        }
    }

    public CitizenEntity(CitizenRaceSO race, CivilizationCombinedBonus civBonuses, LocalCivilizationEvents civEvents, Vector3 startPos, byte ownerID)
    {
        if (race == null) throw new ArgumentNullException(nameof(race));
        if (civBonuses == null) throw new ArgumentNullException(nameof(civBonuses));
        if (civEvents == null) throw new ArgumentNullException(nameof(civEvents));

        Race = race;
        VisualPrefab = race.GetCitizenPrefab();
        WorldPosition = startPos;
        TargetWorldPosition = startPos;
        OwnerID = ownerID;
        this.civCombinedBonuses = civBonuses;
        this.localEvents = civEvents;

        State = CitizenState.Idle;

        stats = new CitizenStats(race.Stats, race.AttributeBonusesSO);
        civEvents.Citizen.InvokeCitizenAdded(this);

        eatAction = new AutoTimedAction(AssignEatTask, 30);
        storeAction = new AutoTimedAction(AssignStoreTask, 10);
        statUpdateAction = new AutoTimedAction(UpdateCitizenStats, 0.5f);

        lastStatUpdateTime = Time.time;
        stats.HealthScript.Died += OnCitizenDied;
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

        CurrentCapacity += amount;

        return amount;
    }

    public float RemoveResource(ResourceGroup group, float amount)
    {
        float removedAmount = 0;
        if (StoredResources.TryGetValue(group, out float storedAmount))
        {
            float actuallyRemoved = Mathf.Min(storedAmount, amount);
            removedAmount = Mathf.Max(0, storedAmount - amount);
            CurrentCapacity = Mathf.Max(0f, CurrentCapacity - actuallyRemoved);

            //Kis memória spórólás
            if (removedAmount <= 0)
            {
                StoredResources.Remove(group);
                if (StoredResources.Count == 0) CurrentCapacity = 0f;
            }
            else
            {
                StoredResources[group] = removedAmount;
            }
        }

        return removedAmount;
    }

    //TODO Lehetne ide egy AddAttributeAccumulation ami egyben kezeli az összeset, gyorsabb lenne ha több van
    public void AddStrengthAccumulation(float amount)
    {
        strengthAccumulation += amount;
        int level = Mathf.FloorToInt(strengthAccumulation / STRENGTH_ACCUMULATION_TO_LEVEL_UP);
        if(level > 0)
        {
            strengthAccumulation -= level * STRENGTH_ACCUMULATION_TO_LEVEL_UP;
            AddStrength(level);
        }
    }

    public void AddAgilityAccumulation(float amount)
    {
        agilityAccumulation += amount;
        int level = Mathf.FloorToInt(agilityAccumulation / AGILITY_ACCUMULATION_TO_LEVEL_UP);
        if (level > 0)
        {
            agilityAccumulation -= level * AGILITY_ACCUMULATION_TO_LEVEL_UP;
            AddAgility(level);
        }
    }

    public void AddIntelligenceAccumulation(float amount)
    {
        intelligenceAccumulation += amount;
        int level = Mathf.FloorToInt(intelligenceAccumulation / INTELLIGENCE_ACCUMULATION_TO_LEVEL_UP);
        if (level > 0)
        {
            intelligenceAccumulation -= level * INTELLIGENCE_ACCUMULATION_TO_LEVEL_UP;
            AddIntelligence(level);
        }
    }

    public void AddStrength(int amount)
    {
        stats.AddStrength(amount);
        AttributeStats delta = new AttributeStats(amount, 0, 0);
        localEvents.Citizen.InvokeCitizenAttributesChanged(this, delta);
    }
    public void AddAgility(int amount)
    {
        stats.AddAgility(amount);
        AttributeStats delta = new AttributeStats(0, amount, 0 );
        localEvents.Citizen.InvokeCitizenAttributesChanged(this, delta);
    }

    public void AddIntelligence(int amount)
    {
        stats.AddIntelligence(amount);
        AttributeStats delta = new AttributeStats(0, 0, amount);
        localEvents.Citizen.InvokeCitizenAttributesChanged(this, delta);
    }

    public int GetStrength => stats.Strength;
    public int GetAgility => stats.Agility;
    public int GetIntelligence => stats.Intelligence;

    public void Eat(float amount)
    {
        stats.Eat(amount);
    }

    public void SetTask(ICitizenTask task)
    {
        CurrentTask = task;
        State = CitizenState.PerformingTask;
    }

    public void AddHappiness(float amount) => stats.Happiness += amount;

    private void UpdateCitizenStats()
    {
        float deltaTime = Time.time - lastStatUpdateTime;
        lastStatUpdateTime = Time.time;

        if (stats.DoHunger(HungerRatePerSec * deltaTime))
        {
            TakeDamage(DMGPerSecForStarving * deltaTime);
        }

        CalcHappiness(deltaTime);
    }

    public void TakeDamage(float damage)
    {
        stats.RemoveHP(damage);
    }

    public void TakeCombatDamage(Combatant combatant, float damage)
    {
        if (combatant != null) localEvents.Military.InvokeEnemyAttackedAFriendly(combatant);
        TakeDamage(damage);
    }

    public void AddFlatMaxHP(string key, float amount) => stats.HealthScript.MaxHealthStat.SetFlatAdditive(key, amount);
    public void RemoveFlatMaxHP(string key) => stats.HealthScript.MaxHealthStat.RemoveFlatAdditive(key);

    public void Dispose()
    {
        stats.HealthScript.Died -= OnCitizenDied;
        CurrentTask?.Cancel();
        localEvents.Citizen.InvokeCitizenRemoved(this);
        isDead = true;
    }

    private void CalcHappiness(float deltaTime)
    {
        float happinessChange = biomeHappinessPerSec + stats.HappinessPerSec;
        AddHappiness(happinessChange * deltaTime);
    }

    void OnCitizenDied(IHealth health)
    {
        Dispose();
    }

    public void WriteCitizenStats()
    {
        Debug.Log(stats.WriteStats());
    }
}
