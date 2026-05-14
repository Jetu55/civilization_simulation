using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class SequentialTaskBase : ICitizenTask
{
    public int Priority { get; protected set; }
    public abstract string Name { get; }
    protected Queue<ICitizenTask> subTasks = new Queue<ICitizenTask>();
    protected ICitizenTask currentSubTask;

    public bool IsCompleted { get; protected set; }
    public event Action<ICitizenTask, TaskResult> OnTaskEnded;

    public SequentialTaskBase(int priority, IEnumerable<ICitizenTask> tasks)
    {
        Priority = priority;
        foreach (ICitizenTask task in tasks)
        {
            subTasks.Enqueue(task);
        }
        IsCompleted = false;
    }

    public abstract ICitizenTask CloneTask();

    public abstract void Start(ITaskSubmitter submitter);

    public abstract void UpdateTask(CitizenEntity entity, CitizenTaskContext context);

    public virtual bool CanBeDoneByCitizen(CitizenEntity entity)
    {
        return false;
    }

    protected abstract void OnSubTaskEnded(ICitizenTask task, TaskResult result);

    protected abstract void ProcessNextTask();

    public virtual void Cancel()
    {
        if (currentSubTask != null)
        {
            currentSubTask.OnTaskEnded -= OnSubTaskEnded;
            currentSubTask.Cancel();
            EndTask(TaskResult.Success);
        }
        subTasks.Clear();
    }

    protected virtual void EndTask(TaskResult result)
    {
        IsCompleted = true;
        OnTaskEnded?.Invoke(this, result);
    }
}
