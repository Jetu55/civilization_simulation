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

    protected void FirstUpdate(CitizenEntity citizen, CitizenTaskContext context)
    {
        isInitialized = true;

        thisCombatant = CombatantPool.Get(citizen);
        //Hozzáadni military managerhez
        //Itt eldönteni, hogy archer lesz-e vagy warrior
    }
}
