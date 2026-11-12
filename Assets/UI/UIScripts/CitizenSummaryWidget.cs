using UnityEngine;
using UnityEngine.UIElements;

public class CitizenSummaryWidget : CivSummaryWidgetTemplate
{
    protected override string MainTitle => "Citizens";

    CivilizationStatManager currentStatManager;

    readonly StatCard citizenCount;
    readonly StatCard averageHappiness;
    readonly StatCard averageStrength;
    readonly StatCard totalStrength;
    readonly StatCard averageAgility;
    readonly StatCard totalAgility;
    readonly StatCard averageIntelligence;
    readonly StatCard totalIntelligence;

    public CitizenSummaryWidget()
    {
        GridContainer grid = new GridContainer();
        ViewRoot.Add(grid);

        citizenCount = new StatCard("Citizen Count");
        grid.Add(citizenCount);

        averageHappiness = new StatCard("Average Happiness");
        grid.Add(averageHappiness);

        averageStrength = new StatCard("Average Strength");
        grid.Add(averageStrength);

        totalStrength = new StatCard("Total Strength");
        grid.Add(totalStrength);

        averageAgility = new StatCard("Average Agility");
        grid.Add(averageAgility);

        totalAgility = new StatCard("Total Agility: ");
        grid.Add(totalAgility);

        averageIntelligence = new StatCard("Average Intelligence");
        grid.Add(averageIntelligence);

        totalIntelligence = new StatCard("Total Intelligence");
        grid.Add(totalIntelligence);
    }

    public override void Bind(Civilization civ)
    {
        base.Bind(civ);
        currentStatManager = civ.CivStatManager;
    }

    public override void Refresh()
    {
        if (currentStatManager == null) return;

        citizenCount.Value = $"{currentStatManager.CitizenCount}";
        averageHappiness.Value = $"{currentStatManager.Happiness.Value:F0}";

        averageStrength.Value = $"{currentStatManager.AverageStrength:F1}";
        totalStrength.Value = $"{currentStatManager.TotalStrength}";

        averageAgility.Value = $"{currentStatManager.AverageAgility:F1}";
        totalAgility.Value = $"{currentStatManager.TotalAgility}";

        averageIntelligence.Value = $"{currentStatManager.AverageIntelligence:F1}";
        totalIntelligence.Value = $"{currentStatManager.TotalIntelligence}";
    }

    public override void Unbind()
    {
        currentStatManager = null;
    }
}
