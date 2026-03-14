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

    public bool IsDepleted => CurrentAmount <= 0;
    //TODO gridevent
    public ResourceEntity(ResourceDataSO resourceData, Vector2Int position)
    {
        if (resourceData == null) throw new ArgumentNullException(nameof(resourceData));

        Position = position;
        ResourceData = resourceData;
        CurrentAmount = Random.Range(resourceData.MinAmount, resourceData.MaxAmount + 1);
    }


    //Majd egy max amount és a gather bonusz
    public float Gather()
    {
        float gathered = Mathf.Min(ResourceData.AmountPerGather, CurrentAmount);
        CurrentAmount -= gathered;
        return gathered;
    }

    override public string ToString()
    {
        return $"{ResourceData.ResourceName} - {CurrentAmount} left";
    }
}