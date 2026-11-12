using UnityEngine.UIElements;

public class BuildingSummaryWidget : CivSummaryWidgetTemplate
{
    protected override string MainTitle => "Buildings";

    readonly StatCard numberOfBuildings;
    readonly StatCard buildingsUnderConstruction;
    readonly StatCard numberOfTerritoryExpanders;
    readonly StatCard averageBuildingHpPercent;

    BuildingManagerQueries currentQueries;

    public BuildingSummaryWidget()
    {
        GridContainer grid = new GridContainer();
        ViewRoot.Add(grid);

        numberOfBuildings = new StatCard("Count");
        grid.Add(numberOfBuildings);

        buildingsUnderConstruction = new StatCard("Constructing");
        grid.Add(buildingsUnderConstruction);

        numberOfTerritoryExpanders = new StatCard("Expanders");
        grid.Add(numberOfTerritoryExpanders);

        averageBuildingHpPercent = new StatCard("Average HP");
        grid.Add(averageBuildingHpPercent);
    }

    public override void Bind(Civilization civ)
    {
        base.Bind(civ);
        currentQueries = civ.BuildingManager.Queries;
    }

    public override void Refresh()
    {
        if (currentQueries == null) return;

        numberOfBuildings.Value = $"{currentQueries.BuildingCount}";
        buildingsUnderConstruction.Value = $"{currentQueries.ActiveConstructionCount}";
        numberOfTerritoryExpanders.Value = $"{currentQueries.BuiltTerritoryExpanderCount()}";
        averageBuildingHpPercent.Value = $"{currentQueries.AverageBuildingHealthPercent():F0}%";
    }

    public override void Unbind()
    {
        currentQueries = null;
    }
}
