using UnityEngine;

[CreateAssetMenu(menuName = "Civilization/BaseNeeds", fileName = "CivilizationBaseNeeds")]
public class CivilizationBaseNeedsSO : ScriptableObject
{
    [SerializeField] float storageCapacityPerCitizen;
    [SerializeField] float healingCapacityPerCitizen;

    public float StorageCapacityPerCitizen => storageCapacityPerCitizen;
    public float HealingCapacityPerCitizen => healingCapacityPerCitizen;
}
