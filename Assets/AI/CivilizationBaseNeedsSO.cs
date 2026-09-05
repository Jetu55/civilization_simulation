using UnityEngine;

[CreateAssetMenu(menuName = "Civilization/BaseNeeds", fileName = "CivilizationBaseNeeds")]
public class CivilizationBaseNeedsSO : ScriptableObject
{
    [SerializeField] int citizenPerTerritoryExpansion;
    [SerializeField] float storageCapacityPerCitizen;
    [SerializeField] float healingCapacityPerCitizen;
    [SerializeField] float citizenPerHousing;

    public float CitizenPerTerritoryExpansion => citizenPerTerritoryExpansion;
    public float StorageCapacityPerCitizen => storageCapacityPerCitizen;
    public float HealingCapacityPerCitizen => healingCapacityPerCitizen;
    public float CitizenPerHousing => citizenPerHousing;
}
