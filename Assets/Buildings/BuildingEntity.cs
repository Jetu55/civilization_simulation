using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BuildingEntity : IGridEntity, ITerritory, ILockGrid, IAttackable
{
    public BuildingDataSO BuildingData { get; private set; }
    public BuildingHP HP { get; private set; }

    //Combat interface getters
    public IHealth GetHealth() => HP.Health;
    public Vector3 GetPosition => InteractPosition;
    public Vector2Int GetGridPosition => Position;
    //

    private readonly Dictionary<BuildingType, IBuildingModule> modules = new Dictionary<BuildingType, IBuildingModule>();

    private readonly LocalCivilizationEvents localEvents;
    public GameObject Prefab { get; }

    public bool IsWalkable => false;
    public int Width => BuildingData.Width;
    public int Height => BuildingData.Height;
    public int LockRadius => BuildingData.LockRadius;
    public Vector2Int Position { get; private set; }
    public Vector3 InteractPosition { get; private set; }
    public byte OwnerID { get; private set; }
    public IEnumerable<BuildingType> ModuleTypes => modules.Keys;
    public IReadOnlyCollection<IBuildingModule> Modules => modules.Values;
    public int TerritoryRadius => BuildingData.TerritoryRadius;
    public bool IsTerritoryExpander => BuildingData.IsTerritoryExpander;
    public List<ResourceGroupValuePair> MaintenanceCosts => BuildingData.MaintenanceCosts;
    public int ModuleCount => modules.Count;

    public bool IsValid { get; private set; } = true;

    public BuildingEntity(BuildingDataSO data, GameObject prefab, Vector2Int position, byte ownerID, BuildingContext buildingContext)
    {
        localEvents = buildingContext.LocalEvents;
        BuildingData = data;
        Position = position;
        InteractPosition = new Vector3(position.x + 0.5f, 0, position.y - 0.5f);
        OwnerID = ownerID;
        Prefab = prefab;
        HP = new BuildingHP(data.BaseMaxHealth, buildingContext);

        HP.Health.Died += OnDied;

        foreach (BuildingServiceDataSO serviceData in data.Services)
        {
            IBuildingModule module = serviceData.CreateModule(buildingContext);

            modules[module.BuildingType] = module;
        }
    }

    public void PlaceEntityToGridSystem(int x, int z, GridSystem gridSystem)
    {
        if (!gridSystem.TryAllocateEntity(this, out int ID)) return;
        gridSystem.AddEntity_(x, z, this, ID);
        gridSystem.AddLock(x, z, this, this);
        gridSystem.AddTerritory(x, z, this, this);
        gridSystem.InvokeEntityAdded(this);
    }

    public void RemoveEntityFromGridSystem(int x, int z, GridSystem gridSystem)
    {
        if (!gridSystem.CheckEntityAvailability(x, z)) return;
        gridSystem.RemoveEntity_(x, z, this);
        gridSystem.RemoveLock(x, z, this, this);
        gridSystem.RemoveTerritory(x, z, this, this);
        gridSystem.InvokeEntityRemoved(this);
    }

    public bool HasModule(BuildingType type)
    {
        return modules.ContainsKey(type);
    }

    public bool TryGetModule<T>(BuildingType type, out T module) where T : class, IBuildingModule
    {
        if (modules.TryGetValue(type, out IBuildingModule value))
        {
            module = value as T;
            return true;
        }
        module = null;
        return false;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="type">Which building type ypu are searching for</param>
    /// <param name="priority">The modules workplace current priority</param>
    /// <returns>true if there is a type you are searcing for and the priority value, false if the module was not found then priority is -1</returns>
    public bool TryGetWorkplaceModuleWorkplacePriority(BuildingType type, out int priority)
    {
        if (modules.TryGetValue(type, out IBuildingModule bModule) && bModule is IWorkplaceModule workplaceModule)
        {
            priority = workplaceModule.GetCurrentWorkplacePriority();
            return true;
        }
        priority = -1;
        return false;
    }

    public void Execute(CitizenEntity citizen)
    {
        foreach (IBuildingModule module in modules.Values)
        {
            module.Execute(citizen);
        }
    }

    public void TakeUnmaintainedDMG() => HP.TakeDamage(HP.Health.MaxHealthStat.Value * 0.1f);
    public void TakeDamage(float damage) => HP.TakeDamage(damage);
    public void TakeCombatDamage(Combatant combatant, float damage)
    {
        if (combatant != null) localEvents.Military.InvokeEnemyAttackedAFriendly(combatant);
        TakeDamage(damage);
    }

    public void Repair() => HP.AddHP(HP.Health.MaxHealthStat.Value * 0.2f);

    public void RemoveBuilding()
    {
        foreach (IBuildingModule module in modules.Values)
        {
            module.OnDestroy();
        }

        HP.Health.Died -= OnDied;
        HP.Dispose();

        localEvents.InvokeBuildingDestroyed(this);
        IsValid = false;
    }

    public override string ToString()
    {
        string desc = $"Building: {BuildingData.BuildingName}, OwnerID: {OwnerID} Modules: ";
        foreach (IBuildingModule module in modules.Values)
        {
            desc += $" {module.ToString()}";
        }
        return desc;
    }

    //UI TEST

    public string CollectionDisplayName => "Building Entity Collection";

    public List<IUIDisplay> GetUICollection()
    {
        List<IUIDisplay> list = new List<IUIDisplay>();
        list.Add(this);

        for (int i = 0; i < modules.Count; i++)
        {
            list.Add(modules.ElementAt(i).Value);
        }

        return list;
    }

    public string DisplayName => "Building Entity";

    public Dictionary<string, string> GetUIStats()
    {
        Dictionary<string, string> stats = new Dictionary<string, string>();
        stats.Add("Building Name: ", BuildingData.BuildingName);

        stats.Add("OwnerID: ", OwnerID.ToString());
        stats.Add("Position: ", Position.ToString());
        stats.Add("Health: ", HP.Health.HP.ToString());

        //foreach(var kvp in modules)
        //{
        //    stats.Add(kvp.Value.DisplayName, "");
        //    stats.AddRange(kvp.Value.GetUIStats());
        //}

        return stats;
    }

    void OnDied(IHealth health) => RemoveBuilding();
}
