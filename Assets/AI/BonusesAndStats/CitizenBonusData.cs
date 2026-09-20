public readonly struct CitizenBonusData
{
    public readonly float GatherSpeedMultiplier;
    public readonly float ConstructionSpeedMultiplier;
    public readonly float CarryCapacityMultiplier;

    public CitizenBonusData(float gather, float construction, float carry)
    {
        GatherSpeedMultiplier = gather;
        ConstructionSpeedMultiplier = construction;
        CarryCapacityMultiplier = carry;
    }

    public static CitizenBonusData operator+(CitizenBonusData a, CitizenBonusData b)
    {
        return new CitizenBonusData(
            a.GatherSpeedMultiplier + b.GatherSpeedMultiplier,
            a.ConstructionSpeedMultiplier + b.ConstructionSpeedMultiplier,
            a.CarryCapacityMultiplier + b.CarryCapacityMultiplier
            );
    }

    public static CitizenBonusData operator -(CitizenBonusData a, CitizenBonusData b)
    {
        return new CitizenBonusData(
            a.GatherSpeedMultiplier - b.GatherSpeedMultiplier,
            a.ConstructionSpeedMultiplier - b.ConstructionSpeedMultiplier,
            a.CarryCapacityMultiplier - b.CarryCapacityMultiplier
            );
    }

    public static CitizenBonusData Zero => new CitizenBonusData(0, 0, 0);
    public static CitizenBonusData One => new CitizenBonusData(1, 1, 1);
}

