using UnityEngine;
using System;

public class AttackingCombatantSubTask : CombatTaskBase
{
    public override string Name => "AttackingCombatSubTask";

    public override int Priority { get; protected set; }

    public override bool IsCompleted { get; protected set; }

    IAttackable currentTarget;
    IAttackable primaryTarget;

    public AttackingCombatantSubTask(int priority, IAttackable primaryTarget) : base(priority)
    {
        this.primaryTarget = primaryTarget ?? throw new ArgumentNullException(nameof(primaryTarget));
    }


    public override ICitizenTask CloneTask()
    {
        throw new NotImplementedException();
    }

    public override void UpdateTask(CitizenEntity executor, CitizenTaskContext context)
    {
        if (IsCompleted) return;
        if (!isInitialized) FirstUpdate(executor, context);

        if(!primaryTarget.IsValid)
        {
            //TODO kérni új célpontot civilizationtől
            isPathGenerated = false;
        }

        if (thisCombatant.TempTarget == null && thisCombatant.EngagedCombatantsCount > 0) 
        {
            //meghívni a tempTarget kiválasztást
            //currentTarget = a kiválasztott combatant
        }
        else
        {
            currentTarget = primaryTarget;
        }

        if (!isPathGenerated)
        {
            //csak 1-et néz előre, hogy ha egy másik mozgó célpontja van akkor azok ne menjenek el egymás mellett feleslegesen
            context.PathFinding.FillPath(executor.Path, executor.PathChanged, executor.WorldPosition, currentTarget.GetPosition, 1);
            isPathGenerated = true;
        }

        if(!executor.HasReachedTarget)
        {
            //has reached targetet itt jobban kell megcsinálni, mert mozgó (TempTarget) célpontnál ha már 1 griden belül van az elég
            //pl másik combatant támadásához nem kell 1 rangen belül lenni, ezt majd equipment is módosíthatja, pl archernek elég lehet x grid is
            executor.MoveAlongPath(context.GridSystem);
            return;
        }
        else
        {

        }
    }

    protected override void EndTask(TaskResult result)
    {
        CombatantPool.Release(thisCombatant);
        throw new NotImplementedException();
    }
}
