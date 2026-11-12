using UnityEngine.UIElements;

public class MilitarySummaryWidget : CivSummaryWidgetTemplate
{
    protected override string MainTitle => "Military";
    readonly StatCard powerCard;
    readonly StatCard conflictCard;
    readonly StatCard attackersCard;
    readonly StatCard defendersCard;
    MilitaryManager currentMilitaryManager;
    CivilizationStatManager currentStatManager;

    public MilitarySummaryWidget()
    {
        GridContainer grid = new GridContainer();
        ViewRoot.Add(grid);

        powerCard = new StatCard("Power");
        grid.Add(powerCard);

        conflictCard = new StatCard("Conflicts");
        grid.Add(conflictCard);

        attackersCard = new StatCard("Own Attackers");
        grid.Add(attackersCard);

        defendersCard = new StatCard("Own Defenders");
        grid.Add(defendersCard);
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

        powerCard.Value = $"{currentStatManager.MilitaryPower:F0}";
        conflictCard.Value = $"{currentMilitaryManager.CivilizationsInWar.Count}";
        attackersCard.Value = $"{currentMilitaryManager.AttackingCombatants.Count}";
        defendersCard.Value = $"{currentMilitaryManager.DefendingCombatants.Count}";
    }

    public override void Unbind()
    {
        currentMilitaryManager = null;
        currentStatManager = null;
    }
}
