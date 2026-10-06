using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Poolable wrapper class for combat units
/// </summary>
public class Combatant
{
    public IDamageable Entity { get; set; } //the CitizenEntity or Anything that can fight and have HP
    public AttributeStatsClass EntityAttributeStats { get; set; } //the entitys attributes
    public CombatantType Type { get; set; } //entitys type
    public IDamageable Target { get; set; } //the target, can be citizen, building, wildlife and other noncombatants that can be damaged etc
    public Combatant TempTarget { get; set; } //if has a Target, but something attacks it (EngagedCombatants) it will switch to TempTarget instead of the Target
    public List<Combatant> EngagedCombatants { get; } = new List<Combatant>(); //other combatants, that challanged this one


    //Pool life cycle methods
    public void ResetForReuse()
    {
        Entity = null;
    }

    public void ClearRuntimeState()
    {
        EngagedCombatants.Clear();
    }
}
