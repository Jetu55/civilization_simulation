public readonly struct AttributeStats
{
    public readonly int Strength;
    public readonly int Agility;
    public readonly int Intelligence;

    public AttributeStats(int strength, int agility, int intelligence)
    {
        Strength = strength;
        Agility = agility;
        Intelligence = intelligence;
    }

    public static AttributeStats operator +(AttributeStats a, AttributeStats b)
    {
        return new AttributeStats(
            a.Strength + b.Strength,
            a.Agility + b.Agility,
            a.Intelligence + b.Intelligence
            );
    }

    public static AttributeStats operator -(AttributeStats a, AttributeStats b)
    {
        return new AttributeStats(
            a.Strength - b.Strength,
            a.Agility - b.Agility,
            a.Intelligence - b.Intelligence
            );
    }

    public AttributeStats Zero => new AttributeStats(0, 0, 0);
}

public class AttributeStatsClass
{
    public AttributeStats AttributeStats { get; set;}
    public AttributeStatsClass(AttributeStats attribStats)
    {
        AttributeStats = attribStats;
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