using UnityEngine;

[CreateAssetMenu(fileName = "MainBuildingServiceData", menuName = "Civilization/Services/MainBuilding")]
public class MainBuildingServiceDataSO : BuildingServiceDataSO
{
    public override float GetScore() => 0;

    public override IBuildingModule CreateModule()
    {
        return new MainBuildingModule();
    }
}