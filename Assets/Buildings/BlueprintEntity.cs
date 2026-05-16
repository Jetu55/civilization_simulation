using System;
using UnityEngine;

public class BlueprintEntity : IGridEntity, ILockGrid
{
    public BuildingDataSO buildingDataSO;

    public bool IsWalkable => false;
    public int Width { get; private set; }
    public int Height { get; private set; }
    public int LockRadius { get; private set; }
    public Vector2Int Position { get; private set; }
    public Vector3 InteractPosition { get; private set; }

    public bool IsValid => !IsCompleted;
    public bool IsCompleted => currentWork >= requiredWork;
    public int TerritoryRadius => buildingDataSO.TerritoryRadius;
    public bool IsTerritoryExpander => buildingDataSO.IsTerritoryExpander;

    private float requiredWork;
    private float currentWork;

    public Action<BlueprintEntity> InvokeBlueprintCompleted;

    public BlueprintEntity(BuildingDataSO buildingDataSO, Vector2Int position, Action<BlueprintEntity> InvokeBlueprintCompleted)
    {
        this.buildingDataSO = buildingDataSO;
        Position = position;
        Width = buildingDataSO.Width;
        Height = buildingDataSO.Height;
        LockRadius = buildingDataSO.LockRadius;
        requiredWork = buildingDataSO.ResourceCostSum;
        this.InvokeBlueprintCompleted = InvokeBlueprintCompleted;
        currentWork = 0;
        InteractPosition = new Vector3(position.x + 0.5f, 0, position.y - 0.5f);
    }

    public void Execute(CitizenEntity citizen)
    {
        if (IsCompleted) return;

        float buildPower = citizen.ConstructionSpeed;
        currentWork += buildPower;

        if (currentWork >= requiredWork)
        {
            Debug.Log($"Blueprint of {buildingDataSO.BuildingName} completed!");
            InvokeBlueprintCompleted?.Invoke(this);
        }
    }

    public override string ToString() => $"Blueprint of {buildingDataSO.BuildingName}: ({currentWork}/{requiredWork})";
}
