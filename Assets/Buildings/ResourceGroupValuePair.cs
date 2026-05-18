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