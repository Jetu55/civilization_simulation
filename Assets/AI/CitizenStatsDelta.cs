public readonly struct CitizenStatsDelta
{
    public readonly int StrengthDelta;
    public readonly int AgilityDelta;
    public readonly int IntelligenceDelta;

    public CitizenStatsDelta(int strengthDelta, int agilityDelta, int intelligenceDelta)
    {
        StrengthDelta = strengthDelta;
        AgilityDelta = agilityDelta;
        IntelligenceDelta = intelligenceDelta;
    }
}

[System.Serializable]
public struct CitizenAttributeAccumulationData
{
    public float StrengthAccumulation;
    public float AgilityAccumulation;
    public float IntelligenceAccumulation;
}

[System.Serializable]
public struct CitizenAttributeWorkModifier
{
    public float StrengthMultiplier;
    public float AgilityMultiplier;
    public float IntelligenceMultiplier;
}