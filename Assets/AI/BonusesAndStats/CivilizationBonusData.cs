public readonly struct CivilizationBonusData
{
    public readonly float BuildingHPMultiplier;
    public readonly float ResourceGenerationMultiplier;
    public readonly float StorageCapacityMultiplier;

    public CivilizationBonusData(float buildingHp, float resGeneration, float storage)
    {
        BuildingHPMultiplier = buildingHp;
        ResourceGenerationMultiplier = resGeneration;
        StorageCapacityMultiplier = storage;
    }

    public static CivilizationBonusData operator+(CivilizationBonusData a, CivilizationBonusData b)
    {
        return new CivilizationBonusData(
            a.BuildingHPMultiplier + b.BuildingHPMultiplier,
            a.ResourceGenerationMultiplier + b.ResourceGenerationMultiplier,
            a.StorageCapacityMultiplier + b.StorageCapacityMultiplier
            );
    }

    public static CivilizationBonusData operator -(CivilizationBonusData a, CivilizationBonusData b)
    {
        return new CivilizationBonusData(
            a.BuildingHPMultiplier - b.BuildingHPMultiplier,
            a.ResourceGenerationMultiplier - b.ResourceGenerationMultiplier,
            a.StorageCapacityMultiplier - b.StorageCapacityMultiplier
            );
    }

    public static CivilizationBonusData Zero => new CivilizationBonusData(0, 0, 0);
}