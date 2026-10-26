using UnityEngine;
using UnityEngine.UIElements;

public class StatLabel : VisualElement
{
    public string SummaryText
    {
        get => SummaryLabel.text;
        set
        {
            if(value == SummaryLabel.text) return;
            SummaryLabel.text = value;
        }
    }

    public string ValueText
    {
        get => ValueLabel.text;
        set
        {
            if(value == ValueLabel.text) return;
            ValueLabel.text = value;
        }
    }

    public Label SummaryLabel { get; }
    public Label ValueLabel { get; }
    public StatLabel(string summaryText = "", string valueText = "")
    {
        style.flexDirection = FlexDirection.Column;
        AddToClassList("statLabel");

        SummaryLabel = new Label(summaryText);
        SummaryLabel.AddToClassList("statLabelSummary");
        Add(SummaryLabel);

        ValueLabel = new Label(valueText);
        ValueLabel.AddToClassList("statLabelValue");
        Add(ValueLabel);
    }

    public void ChangeFlexDirection(FlexDirection direction) => style.flexDirection = direction;
    public void ChangeBackgroundColor(Color color) => style.backgroundColor = color;

    public void SetTemplateToSummaryGridElement()
    {
    }
}
