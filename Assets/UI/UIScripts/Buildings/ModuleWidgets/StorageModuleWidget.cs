public class StorageModuleWidget : BuildingModuleWidgetBase<IStorageModule>
{
    readonly StatCard capacityCard;

    public StorageModuleWidget() : base("Storage Module")
    {
        capacityCard = new StatCard("Provided Max Capacity");
        ViewRoot.Add(capacityCard);
    }

    protected override void OnBind(IStorageModule module)
    {
        if (module == null) return;
        capacityCard.Value = $"{module.MaxStorage:F0}";
    }

    public override void Refresh() { }
}