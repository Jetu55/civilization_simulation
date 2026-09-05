using System;
using System.Collections.Generic;
using UnityEngine;

public class SequentialSharedTask : SequentialTaskBase
{
    public override string Name => "SequentialSharedTask";
    private ITaskSubmitter taskSubmitter;

    public SequentialSharedTask(int priority, IEnumerable<ICitizenTask> tasks) : base(priority, tasks)
    { }

    public override ICitizenTask CloneTask()
    {
        return new SequentialSharedTask(Priority, subTasks);
    }

    public override void Start(ITaskSubmitter submitter)
    {
        taskSubmitter = submitter;
        ProcessNextTask();
    }
    
    protected override void ProcessNextTask()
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

    protected override void OnSubTaskEnded(ICitizenTask task, TaskResult result)
    {
        task.OnTaskEnded -= OnSubTaskEnded;
        //Valami hiba van, akkor az egészet eldobjuk
        if (result == TaskResult.Failure)
        {
            Debug.LogWarning($"SubTask has failed: {task.Name}");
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

    public override void UpdateTask(CitizenEntity citizen, CitizenTaskContext context)
    {
        Debug.LogError("Ez nem kerület be a TaskManagerbe, Start-al kell indítani.");
    }
}
