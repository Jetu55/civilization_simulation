using UnityEngine;

public class DefensiveCombatantSubTask : CombatTaskBase
{
    public override string Name => "DefendingCombatantSubTask";

    public override int Priority { get; protected set; }
    public override bool IsCompleted { get; protected set; }

    bool isPathGenerated = false;

    const int DETECTION_GRID_RANGE = 40;
    AutoTimedAction targetAcquisitionAction;
    AutoTimedAction endTaskAction;

    public DefensiveCombatantSubTask(int piority) : base(piority)
    {
        targetAcquisitionAction = new AutoTimedAction(() =>
        {
            thisCombatant.Target = GetNearbyCombatant(citizen).Target;
        }, 5);

        endTaskAction = new AutoTimedAction(() =>
        {
            EndTask(TaskResult.Success);
        }, 210);
    }

    public override ICitizenTask CloneTask()
    {
        return new DefensiveCombatantSubTask(Priority);
    }

    public override void UpdateTask(CitizenEntity executor, CitizenTaskContext context)
    {
        if (IsCompleted) return;
        if (!isInitialized) FirstUpdate(executor, context);
        if (isPathGenerated)
        {
            if (!citizen.HasReachedTarget)
            {
                citizen.MoveAlongPath(context.GridSystem);
                return;
            }
            else
            {
                isPathGenerated = false;
            }
        }

        IAttackable currentTarget = thisCombatant.CurrentTarget;
        if(currentTarget == null || !currentTarget.IsValid)
        {
            if(targetAcquisitionAction.Run() && thisCombatant.Target == null)
            {
                BuildingEntity building = context.BuildingQueries.GetRandomBuilding();
                Vector3 interactPosition = building.InteractPosition;
                interactPosition.z += 1;
                if (building != null)
                {
                    context.PathFinding.FillPath(citizen.Path, citizen.PathChanged, citizen.WorldPosition, interactPosition);
                    isPathGenerated = true;
                }
            }
        }

        HandleTargetAttackingAndMovement(executor, currentTarget, context);
        endTaskAction.Run();
    }

    Combatant GetNearbyCombatant(CitizenEntity executor)
    {
        Combatant combatant = militaryManager.GetTargetForDefender(executor, GetTargetGridDistance, DETECTION_GRID_RANGE);
        if (combatant == null) return combatant;

        militaryManager.AddCombatantToDefenderEngagements(combatant);
        combatant.CombatantEnded += OnTargetCombatantEnded;
        return combatant;
    }

    void OnTargetCombatantEnded(Combatant combatant) => militaryManager.RemoveCombatantFromDefenderEngagements(combatant);

    protected override void FirstUpdate(CitizenEntity executor, CitizenTaskContext context)
    {
        base.FirstUpdate(executor, context);
        militaryManager.AddCitizenAsDefendingCombatant(executor, thisCombatant);
    }

    protected override void EndTask(TaskResult result)
    {
        base.EndTask(result);
        militaryManager.RemoveCitizenFromDefendingCombatants(citizen);
    }
}
