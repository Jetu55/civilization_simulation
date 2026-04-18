using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "BuildingData", menuName = "Civilization/Building")]
public class BuildingDataSO : ScriptableObject
{
    [SerializeField] private string buildingName;
    [SerializeField] private GameObject prefab;

    [SerializeField] private List<BuildingServiceDataSO> services = new List<BuildingServiceDataSO>();

    [System.Serializable]
    public class ResourceCost
    {
        public ResourceGroup Type;
        public float Cost;
    }
    
    public List<ResourceCost> resourceCosts;

    [Header("Grid Dimensions")]
    [SerializeField] private int width;
    [SerializeField] private int height;
    [SerializeField] private int lockRadius;

    [Header("Territory")]
    [SerializeField] private int territoryRadius;

    [Header("MaxNumber")]
    [SerializeField] private int baseMaxBuilding;

    public string BuildingName => buildingName;
    public GameObject Prefab => prefab;
    public int Width => width;
    public int Height => height;
    public int LockRadius => lockRadius;
    public int TerritoryRadius => territoryRadius;
    public bool IsTerritoryExpander => territoryRadius > 0;
    public float ResourceCostSum => resourceCosts.Sum(rc => rc.Cost);
    public int MaxBuildingNumber => baseMaxBuilding;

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
}
