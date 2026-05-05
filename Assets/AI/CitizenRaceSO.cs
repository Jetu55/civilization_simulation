using UnityEngine;
using Random = UnityEngine.Random;
using System;

[CreateAssetMenu(fileName = "CitizenRaceSO", menuName = "AI/CitizenRaceData")]
public class CitizenRaceSO : ScriptableObject
{
    [SerializeField] private string raceName;
    [SerializeField] private CivilizationBaseNeedsSO baseNeedsSO;

    [Header("Visuals")]
    [SerializeField] private GameObject[] prefabVariations;

    public CitizenBaseStats stats;
    public string RaceName => raceName;
    public GameObject GetPrefab()
    {
        if (prefabVariations == null || prefabVariations.Length == 0) throw new ArgumentException(nameof(prefabVariations) + " it is null or empty");
        return prefabVariations[Random.Range(0, prefabVariations.Length)];
    }

    public CivilizationBaseNeedsSO BaseNeedsSO => baseNeedsSO;
}
