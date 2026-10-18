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
            if (TempTarget != null)
            {
                if (TempTarget.IsValid) return TempTarget;
                TempTarget = null;
            }

            Combatant bestCandidate = null;
            int bestCombatantType = int.MaxValue;
            
            //target priority is the same as the CombatantType enums order
            for (int i = EngagedCombatants.Count - 1; i >= 0; i--)
            {
                Combatant combatant = EngagedCombatants[i];
                if (combatant.Entity != null && combatant.Entity.IsValid)
                {
                    int combatantType = (int)combatant.Type;
                    if (combatantType < bestCombatantType)
                    {
                        bestCombatantType = combatantType;
                        bestCandidate = combatant;
                        if(bestCombatantType == 0) break;
                    }
                }
            }

            if(bestCandidate != null)
            {
                TempTarget = bestCandidate.Entity;
                return TempTarget; ;
            }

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
        //for(int i = EngagedCombatants.Count -1; i >= 0; i--)
        //{
        //    OnCombatantEnded(EngagedCombatants[i]);
        //}
        foreach (Combatant c in EngagedCombatants)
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

    //TODO ez szerintem rossz. itt Entity == combatant.TempTarget és combatant.Target kéne szerintem
    void OnCombatantEnded(Combatant combatant)
    {
        combatant.CombatantEnded -= OnCombatantEnded;
        if (combatant.Entity == TempTarget) TempTarget = null;
        //EngagedCombatants.Remove(combatant);
    }
}
