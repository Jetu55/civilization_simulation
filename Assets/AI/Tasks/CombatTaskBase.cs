using System;
using UnityEngine;

public abstract class CombatTaskBase : ICitizenTask
{
    public abstract string Name { get; }

    public int Priority { get; protected set; }
    public bool IsCompleted { get; protected set; }

    public event Action<ICitizenTask, TaskResult> OnTaskEnded;

    protected Combatant thisCombatant;
    protected bool isInitialized = false;

    protected CitizenEntity citizen;
    protected MilitaryManager militaryManager;
    float nextAttackTime;

    const string ARMOR_STAT_KEY = "armor_maxhp_bonus";
    const string HELMET_STAT_KEY = "helmet_maxhp_bonus";

    public CombatTaskBase(int priority)
    {
        Priority = priority;
    }

    public bool CanBeDoneByCitizen(CitizenEntity citizen) => true;

    public void Cancel()
    {
        EndTask(TaskResult.Interrupted);
    }

    public abstract ICitizenTask CloneTask();

    public void Start(ITaskSubmitter submitter) => submitter.AddCitizenTask(this);

    public abstract void UpdateTask(CitizenEntity executor, CitizenTaskContext context);

    protected void EndTask(TaskResult result)
    {
        if (IsCompleted) return;
        IsCompleted = true;

        if(isInitialized)
        {
            OnCleanUpInitializedState();
            RemoveEquipment();

            if(thisCombatant != null)
            {
                CombatantPool.Release(thisCombatant);
                thisCombatant = null;
            }
        }

        OnTaskEnded?.Invoke(this, result);
    }

    protected abstract void OnCleanUpInitializedState();

    protected virtual void FirstUpdate(CitizenEntity citizen, CitizenTaskContext context)
    {
        isInitialized = true;
        thisCombatant = CombatantPool.Get(citizen);
        this.citizen = citizen;
        militaryManager = context.MilitaryManager;

        if (citizen.GetAgility >= 3 && citizen.GetAgility > citizen.GetStrength)
        {
            thisCombatant.Type = CombatantType.Archer;
            thisCombatant.GridAttackRange = 4;
            thisCombatant.AttackInterval = 1.5f;
        }
        else
        {
            thisCombatant.Type = CombatantType.Warrior;
            thisCombatant.GridAttackRange = 1;
            thisCombatant.AttackInterval = 1.0f;
        }

        citizen.AddFlatMaxHP(ARMOR_STAT_KEY, 10f);
        citizen.AddFlatMaxHP(HELMET_STAT_KEY, 10f);
    }

    protected void RemoveEquipment()
    {
        citizen.RemoveFlatMaxHP(ARMOR_STAT_KEY);
        citizen.RemoveFlatMaxHP(HELMET_STAT_KEY);
        //TODO majd ha lesz equipment itt visszaadni EquipmentManagernek
    }

    protected int GetTargetGridDistance(CitizenEntity executor, IAttackable currentTarget)
    {
        Vector2Int executorGrid = executor.GridPosition;
        Vector2Int targetGrid = currentTarget.GetGridPosition;

        return Math.Max(Math.Abs(executorGrid.x - targetGrid.x), Math.Abs(executorGrid.y - targetGrid.y));
    }

    protected void HandleTargetAttackingAndMovement(CitizenEntity executor, IAttackable currentTarget, CitizenTaskContext context, bool isExecutorAnAttacker)
    {
        if (GetTargetGridDistance(executor, currentTarget) <= thisCombatant.GridAttackRange)
        {
            executor.Path.Clear();
            ExecuteAttack(executor, currentTarget, isExecutorAnAttacker);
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

    void ExecuteAttack(CitizenEntity executor, IAttackable target, bool isExecutorAnAttacker)
    {
        if (Time.time >= nextAttackTime)
        {
            if (isExecutorAnAttacker) target.TakeCombatDamage(thisCombatant, executor.GetDamage);
            else target.TakeDamage(executor.GetDamage);
            nextAttackTime = Time.time + thisCombatant.AttackInterval;
        }
    }
}
