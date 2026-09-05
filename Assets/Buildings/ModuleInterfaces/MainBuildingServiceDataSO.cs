using UnityEngine;

[CreateAssetMenu(fileName = "MainBuildingServiceData", menuName = "Civilization/Services/MainBuilding")]
public class MainBuildingServiceDataSO : BuildingServiceDataSO
{
    public override float GetScore() => 10;

    public override IBuildingModule CreateModule(BuildingContext buildingContext)
    {
        return new MainBuildingModule(ServiceType);
    }
}