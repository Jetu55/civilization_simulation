using System;
using UnityEngine;

public class StorageModule : IStorageModule
{
    public float CurrentCapacity { get; private set; }
    public float MaxCapacity { get; private set; }

    public Type ModuleType => typeof(IStorageModule);

    public StorageModule(float MaxCapacity)
    {
        CurrentCapacity = 0;
        this.MaxCapacity = MaxCapacity;
    }

    private float AddResource(float amount)
    {
        float freeSpace = MaxCapacity - CurrentCapacity;
        float resourceAdded = Mathf.Min(amount, freeSpace);
        CurrentCapacity += resourceAdded;
        return amount - resourceAdded;
    }

    public float RemoveResource(float requestedAmount)
    {
        return Mathf.Min(CurrentCapacity, requestedAmount);
    }

    public void Execute(CitizenEntity citizen)
    {
        citizen.CarriedResourceAmount = AddResource(citizen.CarriedResourceAmount);
    }
}
