using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class ResourceEntity : IGridEntity
{
    public ResourceDataSO ResourceData { get; private set; }
    public float CurrentAmount { get; private set; }

    public bool IsWalkable => true;
    public int Width => 1;
    public int Height => 1;
    public Vector2Int Position { get; private set; }
    public Vector3 InteractPosition { get; private set; }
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
        InteractPosition = new Vector3(position.x + 0.5f, 0, position.y + 0.5f);
    }

    public void PlaceEntityToGridSystem(int x, int z, GridSystem gridSystem)
    {
        if (!gridSystem.TryAllocateEntity(this, out int ID)) return;
        gridSystem.AddEntity_(x, z, this, ID);
        gridSystem.InvokeEntityAdded(this);
    }

    public void RemoveEntityFromGridSystem(int x, int z, GridSystem gridSystem)
    {
        if (!gridSystem.CheckEntityAvailability(x, z)) return;
        gridSystem.RemoveEntity_(x, z, this);
        gridSystem.InvokeEntityRemoved(this);
    }

    public void Execute(CitizenEntity citizen)
    {
        float citizenCapacity = citizen.RemainingCarryCapacity;
        float gathered = Mathf.Min(ResourceData.AmountPerGather * citizen.ResourceGatherSpeed, CurrentAmount, citizenCapacity);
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

    //UI TEST

    public string CollectionDisplayName => "Resource Entity Collection";

    public List<IUIDisplay> GetUICollection()
    {
        List<IUIDisplay> list = new List<IUIDisplay>();
        list.Add(this);
        return list;
    }

    public string DisplayName => "Resource Entity";
    public Dictionary<string, string> GetUIStats()
    {
        Dictionary<string, string> stats = new Dictionary<string, string>();
        stats.Add("Resource Name: ", ResourceData.ResourceGroup.ToString());

        stats.Add("Position: ", Position.ToString());

        stats.Add("Remaining Resources: ", CurrentAmount.ToString());
        stats.Add("Amount per Gather: ", ResourceData.AmountPerGather.ToString());

        return stats;
    }
}