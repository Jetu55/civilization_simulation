using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "ResourceGenerationServiceData", menuName = "Civilization/Services/ResourceGeneration")]
public class ResourceGenerationServiceDataSO : BuildingServiceDataSO
{
    [SerializeField] private float neededWork;
    [SerializeField] private List<ResourceGroupValuePair> resourceYields = new List<ResourceGroupValuePair>();
    [SerializeField] private float minimumTimeBetween;
    [SerializeField] private CitizenAttributeAccumulationData accumulationDataPerSec;
    [SerializeField] private CitizenAttributeWorkModifier workModifier;

    public float NeededWork => neededWork;
    public IReadOnlyList<ResourceGroupValuePair> ResourceYields => resourceYields.AsReadOnly();
    public float MinimumTimeBetween => minimumTimeBetween;
    public CitizenAttributeAccumulationData AccumulationDataPerSec => accumulationDataPerSec;
    public CitizenAttributeWorkModifier WorkModifier => workModifier;

    public override float GetScore() => resourceYields.Sum(kvp => kvp.Value) / (neededWork + minimumTimeBetween);
    public float GetScore(ResourceGroup resGroup) =>
        resourceYields
            .Where(kvp => kvp.Type == resGroup)
            .Sum(kvp => kvp.Value) / (neededWork + minimumTimeBetween);

    public float GetEstimatedProduction(ResourceGroup resGroup) => resourceYields.Where(kvp => kvp.Type == resGroup).Sum(kvp => kvp.Value) / (neededWork / 60 / MaxWorkplace);

    public override IBuildingModule CreateModule(BuildingContext buildingContext)
    {
        float productionScale = (neededWork / 60 / MaxWorkplace);
        return new ResourceGeneratorModule
            (buildingContext, NeededWork,
            ResourceYields, MinimumTimeBetween,
            accumulationDataPerSec, workModifier,
            productionScale,
            UsageCosts,
            ServiceType
            );
    }
}