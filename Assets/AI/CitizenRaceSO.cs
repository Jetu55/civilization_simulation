using UnityEngine;
using Random = UnityEngine.Random;
using System;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "CitizenRaceSO", menuName = "AI/CitizenRaceData")]
public class CitizenRaceSO : ScriptableObject
{
    [SerializeField] string raceName;
    [SerializeField] Sprite icon;
    [SerializeField] CivilizationBaseNeedsSO baseNeedsSO;
    [SerializeField] CitizenAttributeBonusesSO attributeBonusesSO;
    [SerializeField] List<CitizenBiomeHappinessPair> biomeHappiness;

    [Header("Visuals")]
    [SerializeField] GameObject[] prefabVariations;
    [SerializeField] BuildingVisualThemeSO buildingsVisualTheme;

    [SerializeField] CitizenBaseStats stats;
    [SerializeField] List<RaceRelationPair> raceRelationPairs = new();

    float[] happinessPerBiome;
    Dictionary<CitizenRaceSO, float> defaultRelationValueDict = new();

    public string RaceName => raceName;
    public Sprite Icon => icon;
    public BuildingVisualThemeSO BuildingVisuals => buildingsVisualTheme;
    public GameObject GetCitizenPrefab()
    {
        if (prefabVariations == null || prefabVariations.Length == 0) throw new ArgumentException("[CitizenRaceSO]" + nameof(prefabVariations) + " it is null or empty");
        return prefabVariations[Random.Range(0, prefabVariations.Length)];
    }

    public CivilizationBaseNeedsSO BaseNeedsSO => baseNeedsSO;
    public CitizenBaseStats Stats => stats;
    public CitizenAttributeBonusesSO AttributeBonusesSO => attributeBonusesSO;
    public float GetBiomeHappiness(byte biomeIndex) => happinessPerBiome[biomeIndex];

    public float GetDefaultRaceRelations(CitizenRaceSO race) => defaultRelationValueDict.TryGetValue(race, out float value) ? value : 0;

    public void Init(List<BiomeDataSO> biomeList)
    {
        //Biome happiness init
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

        //default Race relation
        defaultRelationValueDict.Clear();
        foreach(RaceRelationPair pair in raceRelationPairs)
        {
            defaultRelationValueDict[pair.TargetRace] = pair.DefaultRelation;
        }
    }
}
