using UnityEngine;
using System;

public class ConflictRelationRoutine : IRoutine
{
    readonly MilitaryManager mm;
    readonly RelationManager rm;
    public float RunFrequency => 60;

    public ConflictRelationRoutine(MilitaryManager mm, RelationManager rm)
    {
        this.mm = mm ?? throw new ArgumentNullException(nameof(mm));
        this.rm = rm ?? throw new ArgumentNullException(nameof(rm));
    }

    public void RunRoutine()
    {
        foreach(byte civId in mm.CivilizationsInWar.Keys)
        {
            rm.TryAddRelationValue(civId, -25);
        }
    }
}
