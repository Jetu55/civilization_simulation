using UnityEngine;
using System;

public class AttackingCombatantSubTask : CombatTaskBase
{
    public override string Name => "AttackingCombatSubTask";

    public override int Priority { get; protected set; }

    public override bool IsCompleted { get; protected set; }

    float nextAttackTime;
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

        Vector2Int executorGrid = executor.GridPosition;
        Vector2Int targetGrid = currentTarget.GetGridPosition;

        int distance = Math.Max(Math.Abs(executorGrid.x - targetGrid.x), Math.Abs(executorGrid.y - targetGrid.y));

        if (distance <= thisCombatant.GridAttackRange)
        {
            executor.Path.Clear();
            ExecuteAttack(executor, currentTarget);
        }
        else
        {
            if (!executor.HasActivePath)
            {
                context.PathFinding.FillPath(executor.Path, executor.PathChanged, executor.WorldPosition, currentTarget.GetPosition, 1);
            }

            executor.MoveAlongPath(context.GridSystem);
        }
    }

    void ExecuteAttack(CitizenEntity executor, IAttackable target)
    {
        if (Time.time >= nextAttackTime)
        {
            target.TakeDamage(executor.GetDamage);
            nextAttackTime = Time.time + thisCombatant.AttackInterval;
            //ide nem kell a tempTarget nullozása, a currentTarget választás megcsinálja
        }
    }

    protected override void EndTask(TaskResult result)
    {
        RemoveEquipment();
        CombatantPool.Release(thisCombatant);
        throw new NotImplementedException();
    }

    protected override void FirstUpdate(CitizenEntity executor, CitizenTaskContext context)
    {
        base.FirstUpdate(executor, context);
        thisCombatant.Target = primaryTarget;
    }
}
