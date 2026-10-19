using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BiomeData", menuName = "Grid/Biome")]
public class BiomeDataSO : ScriptableObject
{
    [SerializeField] private string biomeName;
    [SerializeField] Sprite icon;
    [SerializeField] private Color color;

    [Header("Biome Resources")]
    [SerializeField] private List<ResourceSpawns> spawnableResources;
    [SerializeField] [Range(0f,1f)] private float resourceSpawnChance; //chance for a resource to spawn in this biome

    public string BiomeName => biomeName;
    public Sprite Icon => icon;
    public Color Color => color;
    public List<ResourceSpawns> SpawnableResources => spawnableResources;
    public float ResourceSpawnChance => resourceSpawnChance;
    public List<int> GetResourceWeightList()
    {
        List<int> weightList = new List<int>();
        foreach (var resource in spawnableResources)
        {
            weightList.Add(resource.Weight);
        }
        return weightList;
    }
}

[Serializable]
public struct ResourceSpawns
{   
    public ResourceDataSO Resource;
    //heigher the weight the more likely it is to spawn, affetcted by the other resource weights in the same biome
    public int Weight;
}
