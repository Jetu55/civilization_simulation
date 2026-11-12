public class ResourceGeneratorModuleWidget : BuildingModuleWidgetBase<IResourceGeneratorModule>
{
    readonly StatCard workProgressCard;
    readonly StatCard statusCard;
    readonly StatCard priorityCard;

    public ResourceGeneratorModuleWidget() : base("Resource Generator Module")
    {
        GridContainer grid = new GridContainer(2);
        ViewRoot.Add(grid);

        workProgressCard = new StatCard("Work Progress");
        statusCard = new StatCard("Status");
        priorityCard = new StatCard("Workplace Priority");

        grid.Add(workProgressCard);
        grid.Add(statusCard);
        grid.Add(priorityCard);
    }

    public override void Refresh()
    {
        if (BoundModule == null) return;
        workProgressCard.Value = $"{BoundModule.CurrentWork:F1} / {BoundModule.NeededWork:F0}";
        statusCard.Value = BoundModule.IsActive ? "Active" : "Waiting / Locked";
        priorityCard.Value = $"{BoundModule.GetCurrentWorkplacePriority()}";
    }
}