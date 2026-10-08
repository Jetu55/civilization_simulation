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
    public byte OwnerID { get; set; }

    public IAttackable Target { get; set; } //the target, can be citizen, building, wildlife and other noncombatants that can be damaged etc
    IAttackable TempTarget { get; set; } //if has a Target, but something attacks it (EngagedCombatants) it will switch to TempTarget instead of the Target
    public IAttackable CurrentTarget 
    {
        get
        {
            if (TempTarget != null && TempTarget.IsValid) return TempTarget;
            if (!TempTarget.IsValid) TempTarget = null;

            int type = 999999999;
            int index = -1;
            
            //target priority is the same as the CombatantType enums order
            for (int i = EngagedCombatants.Count - 1; i >= 0; i--)
            {
                if (EngagedCombatants[i].Entity.IsValid)
                {
                    CombatantType combType = EngagedCombatants[i].Type;
                    if (combType == 0)
                    {
                        TempTarget = EngagedCombatants[i].Entity;
                        break;
                    }
                    if((int)combType < type)
                    {
                        index = i;
                        type = (int)combType;
                    }
                }
            }

            if (index > 0) TempTarget = EngagedCombatants[index].Entity;
            return Target;
        }
    }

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
        CombatantEnded?.Invoke(this);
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
        if (combatant == TempTarget) TempTarget = null;
        else EngagedCombatants.Remove(combatant);
    }
}
