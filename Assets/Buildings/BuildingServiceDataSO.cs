using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BuildingServiceDataSO : ScriptableObject
{
    [SerializeField] private BuildingType serviceType;
    [SerializeField] private int maxWorkplace;

    [SerializeField] private List<ResourceGroupValuePair> usageCosts = new List<ResourceGroupValuePair>();

    public List<ResourceGroupValuePair> UsageCosts => usageCosts;

    public BuildingType ServiceType => serviceType;
    public int MaxWorkplace => maxWorkplace;

    public abstract IBuildingModule CreateModule(BuildingContext buildingContext);

    public abstract float GetScore();
}
