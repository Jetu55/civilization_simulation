using System;
using System.Collections.Generic;

public class MilitaryManager : IDisposable
{
    readonly LocalCivilizationEvents localEvents;

    List<byte> CivilizationsInWar { get; } = new List<byte>();

    List<CitizenEntity> AttackingCombatants { get; } = new List<CitizenEntity>();
    

    public MilitaryManager(LocalCivilizationEvents localEvents)
    {
        this.localEvents = localEvents ?? throw new ArgumentNullException(nameof(localEvents));

        localEvents.Military.CitizenJoinedAsAttackingCombatant += OnAttackingCombatantAdded;
        localEvents.Military.CitizenRetiredFromAttackingCombatant += OnAttackingCombatantRemoved;
    }

    public void Dispose()
    {
        localEvents.Military.CitizenJoinedAsAttackingCombatant -= OnAttackingCombatantAdded;
        localEvents.Military.CitizenRetiredFromAttackingCombatant -= OnAttackingCombatantRemoved;
    }

    void OnAttackingCombatantAdded(CitizenEntity citizen) => AttackingCombatants.Add(citizen);
    void OnAttackingCombatantRemoved(CitizenEntity citizen) => AttackingCombatants.Remove(citizen);
}
