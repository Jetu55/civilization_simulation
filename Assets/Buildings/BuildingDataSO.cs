using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BuildingData", menuName = "Civilization/Building")]
public class BuildingDataSO : ScriptableObject
{
    [SerializeField] private string buildingName;
    [SerializeField] private GameObject prefab;

    [Header("Grid Dimensions")]
    [SerializeField] private int width;
    [SerializeField] private int height;
    [SerializeField] private int lockRadius;

    [Header("Territory")]
    [SerializeField] private int territoryRadius;

    public string BuildingName => buildingName;
    public GameObject Prefab => prefab;
    public int Width => width;
    public int Height => height;
    public int LockRadius => lockRadius;
    public int TerritoryRadius => territoryRadius;
}
