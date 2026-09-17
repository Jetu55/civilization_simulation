using System;
using System.Collections.Generic;
using UnityEngine;

public class BuildingVisualThemeSO : ScriptableObject
{
    [SerializeField] List<BuildingSkin> buildingSkins = new();
    [SerializeField] GameObject fallbackPrefab;

    private Dictionary<BuildingDataSO, GameObject> skinDict;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="buildingDataSO">The building we are searching for</param>
    /// <param name="prefab">The gameobject prefab</param>
    /// <returns>True if the gameobject was found in the buildingSkins, false if it returns with the fallback prefab</returns>
    public bool GetPrefab(BuildingDataSO buildingDataSO, out GameObject prefab)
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

        if (skinDict.TryGetValue(buildingDataSO, out prefab)) return true;

        prefab = fallbackPrefab;

        return false;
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
