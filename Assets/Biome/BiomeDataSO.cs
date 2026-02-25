using UnityEngine;

[CreateAssetMenu(fileName = "BiomeData", menuName = "Grid/Biome")]
//Biomeok statjai, később itt lesznek a bonuszok stb
public class BiomeDataSO : ScriptableObject
{
    [SerializeField] private string biomeName;
    [SerializeField] private Color color;

    public string BiomeName => biomeName;
    public Color Color => color;
}
