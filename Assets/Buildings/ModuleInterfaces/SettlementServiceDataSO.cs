using UnityEngine;

[CreateAssetMenu(fileName = "SettlementServiceData", menuName = "Civilization/Services/Settlement")]
public class SettlementServiceDataSO : BuildingServiceDataSO
{
    public override float GetScore() => 10;

    public override IBuildingModule CreateModule(BuildingContext buildingContext)
    {
        return new SettlementBuildingModule(ServiceType);
    }
}