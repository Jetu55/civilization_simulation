using UnityEngine;
using System;

public class AttackingCombatantSubTask : CombatTaskBase
{
    public override string Name => "AttackingCombatantSubTask";

    public override int Priority { get; protected set; }

    public override bool IsCompleted { get; protected set; }

    IAttackable primaryTarget;

    public AttackingCombatantSubTask(int priority, IAttackable primaryTarget) : base(priority)
    {
        this.primaryTarget = primaryTarget ?? throw new ArgumentNullException(nameof(primaryTarget));
    }


    public override ICitizenTask CloneTask()
    {
        return new AttackingCombatantSubTask(Priority, primaryTarget);
    }

    public override void UpdateTask(CitizenEntity executor, CitizenTaskContext context)
    {
        if (IsCompleted) return;
        if (!isInitialized) FirstUpdate(executor, context);

        IAttackable currentTarget = thisCombatant.CurrentTarget;

        if(currentTarget == null || !currentTarget.IsValid)
        {
            //Egyenlőre sikeres a taszk, ha a currentTarget null, az azt jelenti, hogy nincs már célpontja és senki nem harcol vele
            //Később itt lehet, hogy új célpontot fog kérni egy militaryTargetAssignertől vagy valami ilyesmitől
            EndTask(TaskResult.Success);
            return;
        }

        HandleTargetAttackingAndMovement(executor, currentTarget, context, true);
    }

    protected override void FirstUpdate(CitizenEntity executor, CitizenTaskContext context)
    {
        base.FirstUpdate(executor, context);
        thisCombatant.Target = primaryTarget;
        context.MilitaryManager.AddCitizenAsAttackingCombatant(executor, thisCombatant);
    }

    protected override void EndTask(TaskResult result)
    {
        militaryManager.RemoveCitizenFromAttackingCombatants(citizen);
        base.EndTask(result);
    }
}
