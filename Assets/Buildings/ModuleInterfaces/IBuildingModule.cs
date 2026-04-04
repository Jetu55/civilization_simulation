using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IBuildingModule : IExecutable
{
    BuildingType BuildingType { get; }
}

public interface IStorageModule : IBuildingModule
{
    float CurrentCapacity { get; }
    float MaxCapacity { get; }
    //float AddResource(float amount);
    float RemoveResource(float requestedAmount);
}

public interface IHospitalModule : IBuildingModule
{
    float CurrentHealAmount { get; }
}
