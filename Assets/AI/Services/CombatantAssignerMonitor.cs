public class CombatantAssignerMonitor : IMonitor
{
    readonly MilitaryManager mm;
    readonly CivilizationStatManager csm;
    readonly LocalCivilizationEvents localEvents;

    public float MonitorRunFrequency => 5;

    const float DEFENDER_MODIFIER = 0.2f;

    public CombatantAssignerMonitor(MilitaryManager mm, CivilizationStatManager csm, LocalCivilizationEvents localEvents)
    {
        this.mm = mm;
        this.csm = csm;
        this.localEvents = localEvents;
    }

    public void Monitor()
    {
        float EnemiesMilitaryPower = mm.EnemyCivilizationsAttackingPower();
        if (EnemiesMilitaryPower == 0 || mm.DefendingCombatants.Count >= csm.CitizenCount * DEFENDER_MODIFIER) return;

        localEvents.Signals.InvokeInsufficientCombatants();
    }
}
