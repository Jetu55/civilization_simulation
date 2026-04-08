using UnityEngine;

[CreateAssetMenu(fileName = "StorageServiceData", menuName = "Civilization/Services/Storage")]
public class StorageServiceDataSO : BuildingServiceDataSO
{
    [SerializeField] private float MaxCapacity;
    public override float GetScore() => MaxCapacity;

    public override IBuildingModule CreateModule(BuildingContext buildingContext)
    {
        return new StorageModule(MaxCapacity, buildingContext);
    }
}