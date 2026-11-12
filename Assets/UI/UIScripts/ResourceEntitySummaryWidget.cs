public class ResourceEntitySummaryWidget : GridEntityWidgetBase<ResourceEntity>
{
    readonly StatCard resourceNameCard;
    readonly StatCard groupCard;
    readonly StatCard positionCard;
    readonly StatCard remainingAmountCard;
    readonly StatCard gatherRateCard;

    public ResourceEntitySummaryWidget() : base("Resource Node")
    {
        GridContainer grid = new GridContainer(2);
        ViewRoot.Add(grid);

        resourceNameCard = new StatCard("Resource");
        groupCard = new StatCard("Category");
        positionCard = new StatCard("Coordinates");
        remainingAmountCard = new StatCard("Remaining");
        gatherRateCard = new StatCard("Amount / Gather");

        grid.Add(resourceNameCard);
        grid.Add(groupCard);
        grid.Add(positionCard);
        grid.Add(remainingAmountCard);
        grid.Add(gatherRateCard);
    }

    protected override void OnBind(ResourceEntity entity)
    {
        if (entity == null) return;

        resourceNameCard.Value = entity.ResourceData.ResourceName;
        groupCard.Value = entity.ResourceData.ResourceGroup.ToString();
        positionCard.Value = entity.Position.ToString();
        gatherRateCard.Value = $"{entity.ResourceData.AmountPerGather:F1}";
    }

    public override void Refresh()
    {
        if (BoundEntity == null) return;

        remainingAmountCard.Value = $"{BoundEntity.CurrentAmount:F0}";
    }
}