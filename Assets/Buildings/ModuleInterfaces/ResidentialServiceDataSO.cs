using UnityEngine;

[CreateAssetMenu(fileName = "ResidentialServiceData", menuName = "Civilization/Services/Residential")]
public class ResidentialServiceDataSO : BuildingServiceDataSO
{
    public override float GetScore() => citizenSpawnRateBonus;
    [SerializeField]
    [Tooltip("Bonus it provides to the number of citizens spawned: eg. 0.5 -> +50%")]
    float citizenSpawnRateBonus;

    public override IBuildingModule CreateModule(BuildingContext buildingContext)
    {
        return new ResidentialBuildingModule(buildingContext, citizenSpawnRateBonus, ServiceType);
    }
}