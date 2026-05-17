using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BuildingServiceDataSO : ScriptableObject
{
    [SerializeField] private BuildingType serviceType;
    [SerializeField] private int maxWorkplace;

    [SerializeField] private List<ResourceGroupValuePair> useageCosts = new List<ResourceGroupValuePair>();

    public List<ResourceGroupValuePair> UseageCosts => useageCosts;

    public BuildingType ServiceType => serviceType;
    public int MaxWorkplace => maxWorkplace;

    public abstract IBuildingModule CreateModule(BuildingContext buildingContext);

    public abstract float GetScore();
}

/*
[CreateAssetMenu(fileName = "HospitalServiceData", menuName = "Civilization/Services/Hospital")]
public class HospitalServiceDataSO : BuildingServiceDataSO
{
    [SerializeField] private float HealAmount;
    public override float GetScore() => HealAmount;

    public override IBuildingModule CreateModule()
    {
        
    }
}

[CreateAssetMenu(fileName = "SettlementServiceData", menuName = "Civilization/Services/Settlement")]
public class SettlementServiceDataSO : BuildingServiceDataSO
{
    [SerializeField] private float settlementTier;
    public override float GetScore() => settlementTier;

    public override IBuildingModule CreateModule()
    {
        
    }
}
*/
