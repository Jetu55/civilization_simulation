using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BuildingVisualTheme", menuName = "Civilization/BuildingTheme")]
public class BuildingVisualThemeSO : ScriptableObject
{
    [SerializeField] string themeName;
    [SerializeField] List<BuildingSkin> buildingSkins = new();
    [SerializeField] GameObject fallbackPrefab;

    private Dictionary<BuildingDataSO, GameObject> skinDict;

    public GameObject GetPrefab(BuildingDataSO buildingDataSO)
    {
        if (fallbackPrefab == null) throw new ArgumentNullException("[BuildingVisualThemeSO] fallbackPrefab is null");
        if(skinDict == null)
        {
            skinDict = new();
            for (int i = 0; i < buildingSkins.Count; i++)
            {
                if(buildingSkins[i].BuildingData == null || buildingSkins[i].Prefab == null)
                    throw new ArgumentNullException("[BuildingVisualThemeSO] BuildingData or Prefab is null in buildingSkins list");
                skinDict[buildingSkins[i].BuildingData] = buildingSkins[i].Prefab;
            }
        }

        if (skinDict.TryGetValue(buildingDataSO, out GameObject prefab)) return prefab;

        Debug.LogWarning($"[BuildingVisualThemeSO] In {themeName} prefab was not found for {buildingDataSO}, fallback was used instead");

        return fallbackPrefab;
    }

    [Serializable]
    private struct BuildingSkin
    {
        [SerializeField] private BuildingDataSO buildingData;
        [SerializeField] private GameObject prefab;

        public readonly BuildingDataSO BuildingData => buildingData;
        public readonly GameObject Prefab => prefab;
    }
}
