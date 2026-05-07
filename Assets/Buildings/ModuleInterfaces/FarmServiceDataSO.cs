using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "FarmServiceData", menuName = "Civilization/Services/Farm")]
public class FarmServiceDataSO : BuildingServiceDataSO
{
    [SerializeField] private float neededWork;
    [SerializeField] private List<ResourceGroupValuePair> resourceYields = new List<ResourceGroupValuePair>();
    [SerializeField] private float minimumTimeBetween;

    public float NeededWork => neededWork;
    public IReadOnlyList<ResourceGroupValuePair> ResourceYields => resourceYields.AsReadOnly();
    public float MinimumTimeBetween => minimumTimeBetween;

    public override float GetScore() => resourceYields.Sum(kvp => kvp.Value) / (neededWork + minimumTimeBetween);

    public override IBuildingModule CreateModule(BuildingContext buildingContext)
    {
        return new FarmModule(buildingContext, NeededWork, ResourceYields, MinimumTimeBetween);
    }
}