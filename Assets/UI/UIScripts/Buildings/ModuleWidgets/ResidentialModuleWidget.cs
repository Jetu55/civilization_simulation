public class ResidentialModuleWidget : BuildingModuleWidgetBase<IResidentialBuildngModule>
{
    readonly StatCard spawnBonusCard;

    public ResidentialModuleWidget() : base("Residential Module")
    {
        spawnBonusCard = new StatCard("Spawn Rate Bonus");
        ViewRoot.Add(spawnBonusCard);
    }

    protected override void OnBind(IResidentialBuildngModule module)
    {
        if (module == null) return;
        spawnBonusCard.Value = $"+{module.CitizenSpawnRateBonus * 100f:F0}%";
    }

    public override void Refresh() { }
}