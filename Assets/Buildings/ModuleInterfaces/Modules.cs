using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StorageModule : IStorageModule
{
    public float CurrentCapacity { get; private set; }
    public float MaxCapacity { get; private set; }

    public StorageModule(float MaxCapacity)
    {
        CurrentCapacity = 0;
        this.MaxCapacity = MaxCapacity;
    }

    public float AddResource(float amount)
    {
        Debug.LogWarning("Resource added to storage");
        float freeSpace = MaxCapacity - CurrentCapacity;
        float resourceAdded = Mathf.Min(amount, freeSpace);
        CurrentCapacity += resourceAdded;
        return amount - resourceAdded;
    }

    public float RemoveResource(float requestedAmount)
    {
        return Mathf.Min(CurrentCapacity, requestedAmount);
    }
}
