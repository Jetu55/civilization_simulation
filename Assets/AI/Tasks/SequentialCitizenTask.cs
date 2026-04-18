using System;
using System.Collections.Generic;
using UnityEngine;

public class SequentialCitizenTask : ICitizenTask
{
    public int Priority { get; private set; }
    public bool IsCompleted { get; private set; }
    public event Action<ICitizenTask, TaskResult> OnTaskEnded;

    private Queue<ICitizenTask> subTasks = new Queue<ICitizenTask>();
    private ICitizenTask currentSubTask;
    private ITaskSubmitter taskSubmitter;

    public SequentialCitizenTask(int priority, IEnumerable<ICitizenTask> tasks)
    {
        Priority = priority;
        foreach (ICitizenTask task in tasks)
        {
            subTasks.Enqueue(task);
        }
        IsCompleted = false;
    }

    public ICitizenTask CloneTask()
    {
        return new SequentialCitizenTask(Priority, subTasks);
    }

    public void Start(ITaskSubmitter submitter)
    {
        taskSubmitter = submitter;
        ProcessNextTask();
    }
    
    private void ProcessNextTask()
    {
        if(subTasks.Count == 0)
        {
            EndTask(TaskResult.Success);
            return;
        }

        currentSubTask = subTasks.Dequeue();
        currentSubTask.OnTaskEnded += OnSubTaskEnded;

        currentSubTask.Start(taskSubmitter);
    }

    private void OnSubTaskEnded(ICitizenTask task, TaskResult result)
    {
        task.OnTaskEnded -= OnSubTaskEnded;
        //Valami hiba van, akkor az egészet eldobjuk
        if (result == TaskResult.Failure)
        {
            Debug.LogWarning("SubTask has failed");
            EndTask(TaskResult.Failure);
            return;
        }
        //Ha interrupted lett, akkor nem lett teljesen befejezve a feladat, ezért duplikáljuk és betesszük a taskok közé
        else if (result == TaskResult.Interrupted)
        {
            ICitizenTask newTask = task.CloneTask();
            newTask.OnTaskEnded += OnSubTaskEnded;
            newTask.Start(taskSubmitter);
        }
        //Ha kész a subTask akkor indítjuk a következőt
        else if(result == TaskResult.Success)
        {
            ProcessNextTask();
        }
    }

    public void UpdateTask(CitizenEntity citizen, CitizenTaskContext context)
    {
        Debug.LogError("Ez nem kerület be a TaskManagerbe, Start-al kell indítani.");
    }

    public bool CanBeDoneByCitizen(CitizenEntity citizen)
    {
        return false;
    }

    public void Cancel()
    {
        if (currentSubTask != null)
        {
            currentSubTask.Cancel();
            EndTask(TaskResult.Failure);
        }
        subTasks.Clear();
    }

    private void EndTask(TaskResult result)
    {
        IsCompleted = true;
        OnTaskEnded?.Invoke(this, result);
    }
}
