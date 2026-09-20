using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class ModifiableStat
{
    public float BaseValue { get; private set; }

    private float cachedValue;

    private readonly Dictionary<string, float> multipliers = new Dictionary<string, float>();

    public event Action<float> ValueChanged;

    public ModifiableStat(float baseValue)
    {
        SetBaseValue(baseValue);
    }

    public void SetBaseValue(float baseValue)
    {
        BaseValue = baseValue;
        CalcValue();
    }

    public void SetMultiplier(string id, float value)
    {
        if (multipliers.TryGetValue(id, out float currentValue) && currentValue == value) return;

        multipliers[id] = value;
        CalcValue();
    }

    public void RemoveMultiplier(string id)
    {
        if (multipliers.Remove(id))
        {
            CalcValue();
        }
    }

    public float Value => cachedValue;

    private void CalcValue()
    {
        float tempCached = cachedValue;
        cachedValue = BaseValue;

        foreach (float mult in multipliers.Values)
        {
            cachedValue *= mult;
        }

        if(tempCached != cachedValue) ValueChanged?.Invoke(cachedValue);
    }

    public string Stringify()
    {
        StringBuilder sb = new StringBuilder();
        for(int i = 0; i < multipliers.Count; i++)
        {
            sb.Append($"<color=green>{multipliers.ElementAt(i).Key}: {multipliers.ElementAt(i).Value}</color> |");
        }
        return sb.ToString();
    }
}

public class ModifiableStatInt
{
    public int BaseValue { get; private set; }

    private int cachedValue;

    private readonly Dictionary<string, int> additives = new Dictionary<string, int>();

    public event Action<int> ValueChanged;

    public ModifiableStatInt(int baseValue)
    {
        SetBaseValue(baseValue);
    }

    public void SetBaseValue(int baseValue)
    {
        BaseValue = baseValue;
        CalcValue();
    }

    public void SetAdditive(string id, int value)
    {
        if (additives.TryGetValue(id, out int currentValue) && currentValue == value) return;

        additives[id] = value;
        CalcValue();
    }

    public void RemoveAdditive(string id)
    {
        if (additives.Remove(id))
        {
            CalcValue();
        }
    }

    public int Value => cachedValue;

    private void CalcValue()
    {
        int tempCached = cachedValue;
        cachedValue = BaseValue;

        foreach (int add in additives.Values)
        {
            cachedValue += add;
        }

        if (tempCached != cachedValue) ValueChanged?.Invoke(cachedValue);
    }

    public string Stringify()
    {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < additives.Count; i++)
        {
            sb.Append($"<color=green>{additives.ElementAt(i).Key}: {additives.ElementAt(i).Value}</color> |");
        }
        return sb.ToString();
    }
}