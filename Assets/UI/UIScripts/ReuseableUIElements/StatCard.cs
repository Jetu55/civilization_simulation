using UnityEngine;
using UnityEngine.UIElements;

public class StatCard : ContentBox
{
    readonly Label titleLabel;
    readonly Label valueLabel;

    public string Value
    {
        get => valueLabel.text;
        set => valueLabel.text = value;
    }

    public StatCard(string title, string initialValue = "-")
    {
        AddToClassList("stat-card");

        titleLabel = new Label(title);
        titleLabel.AddToClassList("stat-card-title");
        Add(titleLabel);

        valueLabel = new Label(initialValue);
        valueLabel.AddToClassList("stat-card-value");
        Add(valueLabel);
    }
}
