using System;
using System.Collections.Generic;

public class MilitaryManager : IDisposable
{
    readonly LocalCivilizationEvents localEvents;

    List<byte> CivilizationsInWar { get; } = new List<byte>();

    Dictionary<CitizenEntity, Combatant> AttackingCombatants { get; } = new Dictionary<CitizenEntity, Combatant>();


    public MilitaryManager(LocalCivilizationEvents localEvents)
    {
        this.localEvents = localEvents ?? throw new ArgumentNullException(nameof(localEvents));

        localEvents.Citizen.CitizenRemoved += OnCitizenRemoved;
    }

    public void Dispose()
    {
        localEvents.Citizen.CitizenRemoved -= OnCitizenRemoved;
    }

    public void AddCitizenAsCombatant(CitizenEntity citizen, Combatant combatant)
    {
        AttackingCombatants[citizen] = combatant;
        localEvents.Military.InvokeCitizenJoinedAsAttackingCombatant(citizen, combatant);
    }

    void OnCitizenRemoved(CitizenEntity citizen)
    {
        if (AttackingCombatants.TryGetValue(citizen, out Combatant combatant))
        {
            localEvents.Military.InvokeCitizenRetiredFromAtackingCombatant(citizen, combatant);
        }
    }
}
