using UnityEngine;

[CreateAssetMenu(fileName = "StorageServiceData", menuName = "Civilization/Services/Storage")]
public class StorageServiceDataSO : BuildingServiceDataSO
{
    [SerializeField] private float maxCapacity;
    public float MaxCapacity => maxCapacity;
    public override float GetScore() => maxCapacity;

    public override IBuildingModule CreateModule(BuildingContext buildingContext)
    {
        return new StorageModule(maxCapacity, buildingContext, ServiceType);
    }
}