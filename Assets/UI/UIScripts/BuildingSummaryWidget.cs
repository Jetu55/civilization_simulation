using UnityEngine.UIElements;

public class BuildingSummaryWidget : SummaryWidgetTemplate
{
    protected override string MainTitle => "Buildings";

    readonly StatLabel numberOfBuildings;
    readonly StatLabel buildingsUnderConstruction;
    readonly StatLabel numberOfTerritoryExpanders;
    readonly StatLabel averageBuildingHpPercent;

    BuildingManagerQueries currentQueries;

    public BuildingSummaryWidget()
    {
        numberOfBuildings = new StatLabel("Number of buildings: ");
        ViewRoot.Add(numberOfBuildings);

        buildingsUnderConstruction = new StatLabel("Buildings under construction: ");
        ViewRoot.Add(buildingsUnderConstruction);

        numberOfTerritoryExpanders = new StatLabel("Number of territory expanders: ");
        ViewRoot.Add(numberOfTerritoryExpanders);

        averageBuildingHpPercent = new StatLabel("Average Building HP Percent: ");
        ViewRoot.Add(averageBuildingHpPercent);
    }

    public override void Bind(Civilization civ)
    {
        base.Bind(civ);
        currentQueries = civ.BuildingManager.Queries;
    }

    public override void Refresh()
    {
        if (currentQueries == null) return;

        numberOfBuildings.ValueText = $"{currentQueries.BuildingCount}";
        buildingsUnderConstruction.ValueText = $"{currentQueries.ActiveConstructionCount}";
        numberOfTerritoryExpanders.ValueText = $"{currentQueries.BuiltTerritoryExpanderCount()}";
        averageBuildingHpPercent.ValueText = $"{currentQueries.AverageBuildingHealthPercent():F0}%";
    }

    public override void Unbind()
    {
        currentQueries = null;
    }
}
