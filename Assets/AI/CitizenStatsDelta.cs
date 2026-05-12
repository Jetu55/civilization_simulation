public struct CitizenStatsDelta
{
    public int StrengthDelta;
    public int AgilityDelta;
    public int IntelligenceDelta;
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