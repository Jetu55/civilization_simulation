using UnityEngine;

public static class ColorGenerator
{
    public static Color GetColor()
    {
        float r = Random.Range(0.1f, 1f);

        float g;
        do
        {
            g = Random.Range(0.1f, 1f);
        } while (Mathf.Abs(r - g) < 0.1f);

        float b = Random.Range(0.1f, 1f);

        return new Color(r, g, b);
    }
}
