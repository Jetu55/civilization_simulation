using UnityEngine;

[CreateAssetMenu(fileName = "SettlementServiceData", menuName = "Civilization/Services/Settlement")]
public class SettlementServiceDataSO : BuildingServiceDataSO
{
    public override float GetScore() => 0;

    public override IBuildingModule CreateModule(BuildingContext buildingContext)
    {
        return new SettlementBuildingModule();
    }
}