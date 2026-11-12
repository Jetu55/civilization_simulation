using System;
using System.Collections.Generic;
using UnityEngine;

public class BlueprintEntity : IGridEntity, ILockGrid
{
    public BuildingDataSO BuildingData { get; private set; }

    public bool IsWalkable => false;
    public int Width { get; private set; }
    public int Height { get; private set; }
    public int LockRadius { get; private set; }
    public Vector2Int Position { get; private set; }
    public Vector3 InteractPosition { get; private set; }
    public GameObject Prefab { get; }

    public bool IsValid => !IsCompleted;
    public bool IsCompleted => currentWork >= requiredWork;
    public int TerritoryRadius => BuildingData.TerritoryRadius;
    public bool IsTerritoryExpander => BuildingData.IsTerritoryExpander;

    private float requiredWork;
    private float currentWork;

    public Action<BlueprintEntity> InvokeBlueprintCompleted;

    public BlueprintEntity(BuildingDataSO buildingDataSO, GameObject prefab, Vector2Int position, Action<BlueprintEntity> InvokeBlueprintCompleted)
    {
        BuildingData = buildingDataSO;
        Position = position;
        Width = buildingDataSO.Width;
        Height = buildingDataSO.Height;
        LockRadius = buildingDataSO.LockRadius;
        Prefab = prefab;

        requiredWork = buildingDataSO.ResourceCostSum;
        this.InvokeBlueprintCompleted = InvokeBlueprintCompleted;
        currentWork = 0;
        InteractPosition = new Vector3(position.x + 0.5f, 0, position.y - 0.5f);
    }

    public void PlaceEntityToGridSystem(int x, int z, GridSystem gridSystem)
    {
        gridSystem.AddLock(x, z, this, this);
        gridSystem.InvokeEntityAdded(this);
    }

    public void RemoveEntityFromGridSystem(int x, int z, GridSystem gridSystem)
    {
        gridSystem.RemoveLock(x, z, this, this);
        gridSystem.InvokeEntityRemoved(this);
    }

    public void Execute(CitizenEntity citizen)
    {
        if (IsCompleted) return;

        float buildPower = citizen.ConstructionSpeed;
        currentWork += buildPower;

        if (currentWork >= requiredWork)
        {
            Debug.Log($"Blueprint of {BuildingData.BuildingName} completed!");
            InvokeBlueprintCompleted?.Invoke(this);
        }
    }

    public override string ToString() => $"Blueprint of {BuildingData.BuildingName}: ({currentWork}/{requiredWork})";

    //UI TEST

    public string CollectionDisplayName => "Blueprint Entity Collection";

    public List<IUIDisplay> GetUICollection()
    {
        List<IUIDisplay> list = new List<IUIDisplay>();
        list.Add(this);
        return list;
    }

    public string DisplayName => "Blueprint Entity";
    public Dictionary<string, string> GetUIStats()
    {
        Dictionary<string, string> stats = new Dictionary<string, string>();
        stats.Add("Building Name: ", BuildingData.BuildingName);
        stats.Add("RequiredWork: ", requiredWork.ToString());
        stats.Add("CurrentWork: ", currentWork.ToString());
        stats.Add("Position: ", Position.ToString());

        return stats;
    }
}
