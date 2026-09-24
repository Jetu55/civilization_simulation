using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class ModifiableStat
{
    public float BaseValue { get; private set; }

    /// <summary>
    /// Value is equal to to (BaseDamage + AllAdditives) * AllMultiplicativeBonuses + AllFlatAdditives
    /// Value is cached, only recalculated if the modifiers changed
    /// </summary>
    public float Value => cachedValue;

    float cachedValue;

    readonly Dictionary<string, float> multipliers = new Dictionary<string, float>();
    readonly Dictionary<string, float> additives = new Dictionary<string, float>();
    readonly Dictionary<string, float> flatAdditives = new Dictionary<string, float>();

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

    public void SetMultiplier(string id, float value) => AddBonus(multipliers, id, value);

    public void RemoveMultiplier(string id) => RemoveBonus(multipliers, id);

    public void SetAdditive(string id, float value) => AddBonus(additives, id, value);

    public void RemoveAdditive(string id) => RemoveBonus(additives, id);

    public void SetFlatAdditive(string id, float value) => AddBonus(flatAdditives, id, value);

    public void RemoveFlatAdditive(string id) => RemoveBonus(flatAdditives, id);

    void AddBonus(Dictionary<string, float> dict, string id, float value)
    {
        if (dict.TryGetValue(id, out float currentValue) && currentValue == value) return;

        dict[id] = value;
        CalcValue();
    }

    void RemoveBonus(Dictionary<string, float> dict, string id)
    {
        if (dict.Remove(id)) CalcValue();
    }

    private void CalcValue()
    {
        float tempCached = cachedValue;
        cachedValue = BaseValue;

        foreach (float add in additives.Values) cachedValue += add;

        foreach (float mult in multipliers.Values) cachedValue *= mult;

        foreach (float flat in flatAdditives.Values) cachedValue += flat;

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