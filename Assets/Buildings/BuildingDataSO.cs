using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "BuildingData", menuName = "Civilization/Building")]
public class BuildingDataSO : ScriptableObject
{
    [SerializeField] private string buildingName;

    [SerializeField] private List<BuildingServiceDataSO> services = new List<BuildingServiceDataSO>();
    [SerializeField] private List<ResourceGroupValuePair> resourceCosts = new List<ResourceGroupValuePair>();
    [SerializeField] private List<ResourceGroupValuePair> maintenanceCosts = new List<ResourceGroupValuePair>();

    [Header("Grid Dimensions")]
    [SerializeField] private int width;
    [SerializeField] private int height;
    [SerializeField] private int lockRadius;

    [Header("Territory")]
    [SerializeField] private int territoryRadius;

    [Header("MaxNumber")]
    [SerializeField] private int baseMaxBuilding;

    [Header("Other Stats")]
    [SerializeField] float baseMaxHealth;

    public List<ResourceGroupValuePair> ResourceCosts => resourceCosts;
    public List<ResourceGroupValuePair> MaintenanceCosts => maintenanceCosts;

    public string BuildingName => buildingName;
    public int Width => width;
    public int Height => height;
    public int LockRadius => lockRadius;
    public int TerritoryRadius => territoryRadius;
    public bool IsTerritoryExpander => territoryRadius > 0;
    public float ResourceCostSum => ResourceCosts.Sum(rc => rc.Value);
    public int MaxBuildingNumber => baseMaxBuilding;
    public float BaseMaxHealth => baseMaxHealth;


    public IReadOnlyList<BuildingServiceDataSO> Services => services.AsReadOnly();

    public bool TryGetServiceScore(BuildingType neededType, out float score)
    {
        foreach (BuildingServiceDataSO service in services)
        {
            if(neededType == service.ServiceType)
            {
                score = service.GetScore();
                return true;
            }
        }
        score = 0;
        return false;
    }

    public bool TryGetService<T>(out T service) where T : BuildingServiceDataSO
    {
        foreach (BuildingServiceDataSO bsd in services)
        {
            if(bsd is T matchedService)
            {
                service = matchedService;
                return true;
            }
        }
        service = null;
        return false;
    }

    public bool HasBuildingType(BuildingType type)
    {
        foreach (BuildingServiceDataSO bsd in services)
        {
            if (bsd.ServiceType == type)
            {
                return true;
            }
        }
        return false;
    }
}
