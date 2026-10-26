using UnityEngine;
using UnityEngine.UIElements;

public class CitizenSummaryWidget : SummaryWidgetTemplate
{
    protected override string MainTitle => "Citizens";

    CivilizationStatManager currentStatManager;

    readonly StatLabel citizenCount;
    readonly StatLabel averageHappiness;
    readonly StatLabel averageStrength;
    readonly StatLabel totalStrength;
    readonly StatLabel averageAgility;
    readonly StatLabel totalAgility;
    readonly StatLabel averageIntelligence;
    readonly StatLabel totalIntelligence;

    public CitizenSummaryWidget()
    {
        citizenCount = new StatLabel("Citizen Count: ");
        ViewRoot.Add(citizenCount);

        averageHappiness = new StatLabel("Average Happiness: ");
        ViewRoot.Add(averageHappiness);

        averageStrength = new StatLabel("Average Strength: ");
        ViewRoot.Add(averageStrength);

        totalStrength = new StatLabel("Total Strength: ");
        ViewRoot.Add(totalStrength);

        averageAgility = new StatLabel("Average Agility: ");
        ViewRoot.Add(averageAgility);

        totalAgility = new StatLabel("Total Agility: ");
        ViewRoot.Add(totalAgility);

        averageIntelligence = new StatLabel("Average Intelligence: ");
        ViewRoot.Add(averageIntelligence);

        totalIntelligence = new StatLabel("Total Intelligence: ");
        ViewRoot.Add(totalIntelligence);
    }

    public override void Bind(Civilization civ)
    {
        base.Bind(civ);
        currentStatManager = civ.CivStatManager;
    }

    public override void Refresh()
    {
        if (currentStatManager == null) return;

        citizenCount.ValueText = $"{currentStatManager.CitizenCount}";
        averageHappiness.ValueText = $"{currentStatManager.Happiness.Value:F0}";

        averageStrength.ValueText = $"{currentStatManager.AverageStrength:F1}";
        totalStrength.ValueText = $"{currentStatManager.TotalStrength}";

        averageAgility.ValueText = $"{currentStatManager.AverageAgility:F1}";
        totalAgility.ValueText = $"{currentStatManager.TotalAgility}";

        averageIntelligence.ValueText = $"{currentStatManager.AverageIntelligence:F1}";
        totalIntelligence.ValueText = $"{currentStatManager.TotalIntelligence}";
    }

    public override void Unbind()
    {
        currentStatManager = null;
    }
}
