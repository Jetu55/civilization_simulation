using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class MaintenanceRoutine : IRoutine
{
    private readonly BuildingManagerQueries bmq;
    private readonly IResourceManager rm;

    public MaintenanceRoutine(BuildingManagerQueries bmq, IResourceManager rm)
    {
        this.bmq = bmq ?? throw new ArgumentNullException(nameof(bmq));
        this.rm = rm ?? throw new ArgumentNullException(nameof(rm));
    }

    public float RunFrequency => 5f;
    public void RunRoutine()
    {
        IReadOnlyList<BuildingEntity> buildings = bmq.Buildings;
        for(int i = 0; i < buildings.Count; i++)
        {
            if (!rm.TryRemoveResources(buildings[i].MaintenanceCosts))
            {
                buildings[i].TakeUnmaintainedDMG();
            }
        }
    }
}
