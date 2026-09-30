[System.Serializable]
public class ResourceGroupValuePair
{
    public ResourceGroup Type;
    public float Value;

    public string String()
    {
        return $"{Type}: {Value} ";
    }
}

[System.Serializable]
public readonly struct ResourceGroupValuePairStruct
{
    public readonly ResourceGroup Group;
    public readonly float Value;

    public ResourceGroupValuePairStruct(ResourceGroup group, float value)
    {
        this.Group = group;
        this.Value = value;
    }

    public string String()
    {
        return $"{Group}: {Value} ";
    }
}