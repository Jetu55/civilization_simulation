public class CombatantAssignerMonitor : IMonitor
{
    readonly MilitaryManager mm;
    readonly CivilizationStatManager csm;
    readonly LocalCivilizationEvents localEvents;

    public float MonitorRunFrequency => 5;

    const float DEFENDER_MODIFIER = 0.1f;
    const float ATTACKER_MODIFIER = 0.1f;

    public CombatantAssignerMonitor(MilitaryManager mm, CivilizationStatManager csm, LocalCivilizationEvents localEvents)
    {
        this.mm = mm;
        this.csm = csm;
        this.localEvents = localEvents;
    }

    public void Monitor()
    {
        bool needsDefenders = mm.DefendingCombatants.Count < csm.CitizenCount * DEFENDER_MODIFIER;
        bool needsAttackers = mm.CivilizationsInWar.Count > 0 && mm.AttackingCombatants.Count < csm.CitizenCount * ATTACKER_MODIFIER;

        if (needsDefenders || needsAttackers)
        {
            localEvents.Signals.InvokeInsufficientCombatants();
        }
    }
}
