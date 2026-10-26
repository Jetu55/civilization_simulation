using UnityEngine.UIElements;

public class MilitarySummaryWidget : SummaryWidgetTemplate
{
    protected override string MainTitle => "Military";
    readonly StatLabel militaryPower;
    readonly StatLabel civilizationsInWar;
    readonly StatLabel currentAttackerCount;
    readonly StatLabel currentDefenderCount;
    MilitaryManager currentMilitaryManager;
    CivilizationStatManager currentStatManager;

    public MilitarySummaryWidget()
    {
        GridTemplate grid = new GridTemplate(FlexDirection.Row, 2);
        ViewRoot.Add(grid);

        militaryPower = new StatLabel("Power:");
        militaryPower.SetTemplateToSummaryGridElement();
        grid.Add(militaryPower);

        civilizationsInWar = new StatLabel("Conflicts: ");
        civilizationsInWar.SetTemplateToSummaryGridElement();
        grid.Add(civilizationsInWar);

        currentAttackerCount = new StatLabel("Own Attackers: ");
        currentAttackerCount.SetTemplateToSummaryGridElement();
        grid.Add(currentAttackerCount);

        currentDefenderCount = new StatLabel("Own Defenders: ");
        currentDefenderCount.SetTemplateToSummaryGridElement();
        grid.Add(currentDefenderCount);
    }

    public override void Bind(Civilization civ)
    {
        base.Bind(civ);
        currentMilitaryManager = civ.MilitaryManager;
        currentStatManager = civ.CivStatManager;
    }

    public override void Refresh()
    {
        if (currentMilitaryManager == null || currentStatManager == null) return;

        militaryPower.ValueText = $"{currentStatManager.MilitaryPower:F0}";
        civilizationsInWar.ValueText = $"{currentMilitaryManager.CivilizationsInWar.Count}";
        currentAttackerCount.ValueText = $"{currentMilitaryManager.AttackingCombatants.Count}";
        currentDefenderCount.ValueText = $"{currentMilitaryManager.DefendingCombatants.Count}";
    }

    public override void Unbind()
    {
        currentMilitaryManager = null;
        currentStatManager = null;
    }
}
