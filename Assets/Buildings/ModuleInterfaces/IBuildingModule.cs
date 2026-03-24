using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IBuildingModule
{
    public void Execute(CitizenEntity citizen);
    Type ModuleType { get; }
}

public interface IStorageModule : IBuildingModule
{
    float CurrentCapacity { get; }
    float MaxCapacity { get; }
    //float AddResource(float amount);
    float RemoveResource(float requestedAmount);
}

public interface IHospitalModul : IBuildingModule
{
    float CurrentHealAmount { get; }
}
