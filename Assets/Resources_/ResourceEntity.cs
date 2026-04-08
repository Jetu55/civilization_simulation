using UnityEngine;
using Random = UnityEngine.Random;
using System;

public class ResourceEntity : IGridEntity
{
    public ResourceDataSO ResourceData { get; private set; }
    public float CurrentAmount { get; private set; }

    public bool IsWalkable => true;
    public int Width => 1;
    public int Height => 1;
    public int LockRadius => 0;
    public Vector2Int Position { get; private set; }
    public bool IsValid { get; private set; }

    private GridEvents gridEvents;
    public ResourceEntity(ResourceDataSO resourceData, Vector2Int position, GridEvents gridEvents)
    {
        if (resourceData == null) throw new ArgumentNullException(nameof(resourceData));
        if (gridEvents == null) throw new ArgumentNullException(nameof(gridEvents));

        Position = position;
        ResourceData = resourceData;
        CurrentAmount = Random.Range(resourceData.MinAmount, resourceData.MaxAmount + 1);
        this.gridEvents = gridEvents;
        IsValid = true;
    }

    public void Execute(CitizenEntity citizen)
    {
        float citizenCapacity = citizen.RemainingCarryCapacity;
        float gathered = Mathf.Min(ResourceData.AmountPerGather, CurrentAmount, citizenCapacity);
        CurrentAmount -= gathered;
        citizen.AddResource(ResourceData.ResourceGroup, gathered);

        if(CurrentAmount <= 0 && IsValid)
        {
            IsValid = false;
            gridEvents.InvokeRemoveEntity(this);
        }
    }

    override public string ToString()
    {
        return $"{ResourceData.ResourceName} - {CurrentAmount} left";
    }
}