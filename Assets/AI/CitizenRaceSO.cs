using UnityEngine;
using Random = UnityEngine.Random;
using System;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "CitizenRaceSO", menuName = "AI/CitizenRaceData")]
public class CitizenRaceSO : ScriptableObject
{
    [SerializeField] private string raceName;
    [SerializeField] private CivilizationBaseNeedsSO baseNeedsSO;
    [SerializeField] private CitizenAttributeBonusesSO attributeBonusesSO;
    [SerializeField] private List<CitizenBiomeHappinessPair> biomeHappiness;

    [Header("Visuals")]
    [SerializeField] private GameObject[] prefabVariations;

    [SerializeField] private CitizenBaseStats stats;
    private float[] happinessPerBiome;
    public string RaceName => raceName;
    public GameObject GetPrefab()
    {
        if (prefabVariations == null || prefabVariations.Length == 0) throw new ArgumentException(nameof(prefabVariations) + " it is null or empty");
        return prefabVariations[Random.Range(0, prefabVariations.Length)];
    }

    public CivilizationBaseNeedsSO BaseNeedsSO => baseNeedsSO;
    public CitizenBaseStats Stats => stats;
    public CitizenAttributeBonusesSO AttributeBonusesSO => attributeBonusesSO;
    public float GetBiomeHappiness(byte biomeIndex) => happinessPerBiome[biomeIndex];

    public void InitHappinessMultipliers(List<BiomeDataSO> biomeList)
    {
        if(biomeList == null || biomeList.Count == 0)
        {
            Debug.LogError("[CitizenRaceSO] BiomeList is empty or null, cannot initialize biome happiness.");
            return;
        }

        happinessPerBiome = new float[biomeList.Count];
        for (int i = 0; i < biomeList.Count; i++)
        {
            happinessPerBiome[i] = 1f;
            foreach (CitizenBiomeHappinessPair pair in biomeHappiness)
            {
                if(pair.BiomeSO == biomeList[i])
                {
                    happinessPerBiome[i] = pair.BiomeHappiness;
                    break;
                }
            }
        }
    }
}
