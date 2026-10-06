public readonly struct CivilizationBonusData
{
    public readonly float BuildingHPMultiplier;
    public readonly float ResourceGenerationMultiplier;
    public readonly float StorageCapacityMultiplier;
    public readonly float CitizenSpawnRate;

    public CivilizationBonusData(float buildingHp, float resGeneration, float storage, float citizenSpawnRate)
    {
        BuildingHPMultiplier = buildingHp;
        ResourceGenerationMultiplier = resGeneration;
        StorageCapacityMultiplier = storage;
        CitizenSpawnRate = citizenSpawnRate;
    }

    public static CivilizationBonusData operator+(CivilizationBonusData a, CivilizationBonusData b)
    {
        return new CivilizationBonusData(
            a.BuildingHPMultiplier + b.BuildingHPMultiplier,
            a.ResourceGenerationMultiplier + b.ResourceGenerationMultiplier,
            a.StorageCapacityMultiplier + b.StorageCapacityMultiplier,
            a.CitizenSpawnRate + b.CitizenSpawnRate
            );
    }

    public static CivilizationBonusData operator -(CivilizationBonusData a, CivilizationBonusData b)
    {
        return new CivilizationBonusData(
            a.BuildingHPMultiplier - b.BuildingHPMultiplier,
            a.ResourceGenerationMultiplier - b.ResourceGenerationMultiplier,
            a.StorageCapacityMultiplier - b.StorageCapacityMultiplier,
            a.CitizenSpawnRate - b.CitizenSpawnRate
            );
    }

    public static CivilizationBonusData Zero => new CivilizationBonusData(0, 0, 0, 0);
    public static CivilizationBonusData One => new CivilizationBonusData(1, 1, 1, 1);
}