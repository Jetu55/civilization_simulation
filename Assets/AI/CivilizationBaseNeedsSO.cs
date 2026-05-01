using UnityEngine;

[CreateAssetMenu(menuName = "Civilization/BaseNeeds", fileName = "CivilizationBaseNeeds")]
public class CivilizationBaseNeedsSO : ScriptableObject
{
    [SerializeField] int citizenPerTerritoryExpansion;
    [SerializeField] float storageCapacityPerCitizen;
    [SerializeField] float healingCapacityPerCitizen;

    public float CitizenPerTerritoryExpansion => citizenPerTerritoryExpansion;
    public float StorageCapacityPerCitizen => storageCapacityPerCitizen;
    public float HealingCapacityPerCitizen => healingCapacityPerCitizen;
}
