using UnityEngine;

public class DefendingCombatantSubTask : CombatTaskBase
{
    public override string Name => "DefendingCombatantSubTask";

    bool isPathGenerated = false;

    const int DETECTION_GRID_RANGE = 40;
    AutoTimedAction targetAcquisitionAction;
    DelayedTimedAction endTaskAction;

    Combatant currentEngagedEnemy;

    public DefendingCombatantSubTask(int piority) : base(piority)
    {
        targetAcquisitionAction = new AutoTimedAction(AcquireNewTarget, 12f, 0.75f, 1.5f);

        endTaskAction = new DelayedTimedAction(() => {
            if ((thisCombatant.CurrentTarget == null || !thisCombatant.CurrentTarget.IsValid))
            {
                EndTask(TaskResult.Success);
            }
            }, 210f);
    }

    public override ICitizenTask CloneTask()
    {
        return new DefendingCombatantSubTask(Priority);
    }

    public override void UpdateTask(CitizenEntity executor, CitizenTaskContext context)
    {
        //using (PerformanceLogger.Sample("Task.DefendingCombatantSubTask"))
        {
            if (IsCompleted) return;
            if (!isInitialized) FirstUpdate(executor, context);

            IAttackable currentTarget = thisCombatant.CurrentTarget;

            if(currentTarget == null || !currentTarget.IsValid)
            {
                if(targetAcquisitionAction.Run() && thisCombatant.Target == null)
                {
                    //Nem várja meg, hogy elérje az épületet
                    BuildingEntity building = context.BuildingQueries.GetRandomBuilding();
                    if(building != null)
                    {
                        Vector3 interactPosition = building.InteractPosition;
                        interactPosition.x += 1;
                        context.PathFinding.FillPath(citizen.Path, citizen.PathChanged, citizen.WorldPosition, interactPosition);
                        isPathGenerated = true;
                    }
                }

                if (isPathGenerated)
                {
                    if (!citizen.HasReachedTarget)
                    {
                        citizen.MoveAlongPath(context.GridSystem);
                    }
                    else
                    {
                        isPathGenerated = false;
                    }
                }

                endTaskAction.Run();
                return;
            }

            isPathGenerated = false;
            HandleTargetAttackingAndMovement(executor, currentTarget, context, false);
            endTaskAction.Run();
        }
    }

    void AcquireNewTarget()
    {
        Combatant enemyCombatant = militaryManager.GetTargetForDefender(citizen, GetTargetGridDistance, DETECTION_GRID_RANGE);
        if (enemyCombatant != null && enemyCombatant.Entity != null && enemyCombatant.Entity.IsValid)
        {
            ClearCurrentEngagedEnemy();

            currentEngagedEnemy = enemyCombatant;
            thisCombatant.Target = enemyCombatant.Entity;
            militaryManager.AddCombatantToDefenderEngagements(enemyCombatant);
            enemyCombatant.CombatantEnded += OnTargetCombatantEnded;

            enemyCombatant.AddEngagedCombatant(thisCombatant);
        }
    }

    void OnTargetCombatantEnded(Combatant combatant)
    {
        ClearCurrentEngagedEnemy();
    }

    void ClearCurrentEngagedEnemy()
    {
        if (currentEngagedEnemy != null)
        {
            currentEngagedEnemy.CombatantEnded -= OnTargetCombatantEnded;
            militaryManager.RemoveCombatantFromDefenderEngagements(currentEngagedEnemy);
            currentEngagedEnemy = null;
            thisCombatant.Target = null;
        }
    }

    protected override void FirstUpdate(CitizenEntity executor, CitizenTaskContext context)
    {
        base.FirstUpdate(executor, context);
        militaryManager.AddCitizenAsDefendingCombatant(executor, thisCombatant);
    }

    protected override void OnCleanUpInitializedState()
    {
        ClearCurrentEngagedEnemy();
        militaryManager.RemoveCitizenFromDefendingCombatants(citizen);
    }
}
