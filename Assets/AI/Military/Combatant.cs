using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Poolable wrapper class for combat units
/// </summary>
public class Combatant
{
    public ICombatant Entity { get; set; } //the CitizenEntity or Anything that can fight and have HP
    public CombatantType Type { get; set; } //entitys type
    public IAttackable Target { get; set; } //the target, can be citizen, building, wildlife and other noncombatants that can be damaged etc
    public IAttackable TempTarget { get; set; } //if has a Target, but something attacks it (EngagedCombatants) it will switch to TempTarget instead of the Target
    public byte OwnerID { get; set; }
    public int EngagedCombatantsCount => EngagedCombatants.Count;

    public int GridAttackRange { get; set; }
    public float AttackInterval { get; set; }

    List<Combatant> EngagedCombatants { get; } = new List<Combatant>(); //other combatants, that challanged this one

    public event Action<Combatant> CombatantEnded;

    //Pool life cycle methods
    public void ResetForReuse()
    {
        Entity = null;
    }

    public void ClearRuntimeState()
    {
        foreach(Combatant c in EngagedCombatants)
        {
            OnCombatantEnded(c);
        }
        EngagedCombatants.Clear();
    }

    public void AddEngagedCombatant(Combatant combatant)
    {
        combatant.CombatantEnded += OnCombatantEnded;
        EngagedCombatants.Add(combatant);
    }

    void OnCombatantEnded(Combatant combatant)
    {
        combatant.CombatantEnded -= OnCombatantEnded;
    }
}
