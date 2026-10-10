using System;
using UnityEngine;

public abstract class CombatTaskBase : ICitizenTask
{
    public abstract string Name { get; }

    public abstract int Priority { get; protected set; }

    public abstract bool IsCompleted { get; protected set; }

    public event Action<ICitizenTask, TaskResult> OnTaskEnded;

    protected Combatant thisCombatant;
    protected bool isInitialized = false;
    protected bool isPathGenerated = false;

    CitizenEntity citizen;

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

    protected abstract void EndTask(TaskResult result);

    protected virtual void FirstUpdate(CitizenEntity citizen, CitizenTaskContext context)
    {
        isInitialized = true;
        thisCombatant = CombatantPool.Get(citizen);
        this.citizen = citizen;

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

        context.MilitaryManager.AddCitizenAsCombatant(citizen, thisCombatant);
    }

    protected void RemoveEquipment()
    {
        citizen.RemoveFlatMaxHP(ARMOR_STAT_KEY);
        citizen.RemoveFlatMaxHP(HELMET_STAT_KEY);
        //TODO majd ha lesz equipment itt visszaadni EquipmentManagernek
    }
}
