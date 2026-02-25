//tárolja egy gridnek az adatait, milyen biome, milyen épület majd, hol van stb
public class GridNode
{
    public int X { get; private set; } //X coordinate (left, right)
    public int Z { get; private set; } //Z coordinate (forward, backward)

    public BiomeDataSO BiomeData { get; private set; }//this grids biomes data

    public GridNode(int x, int z, BiomeDataSO biomeData)
    {
        X = x;
        Z = z;
        BiomeData = biomeData;
    }

    public void ChangeBiomeData(BiomeDataSO biomeData)
    {
        BiomeData = biomeData;
    }

    override public string ToString()
    {
        return "X: " + X + ", Z: " + Z + ", Biome Name: " + BiomeData.BiomeName;
    }
}
