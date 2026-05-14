using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SequentialSoloTask : SequentialTaskBase
{
    public override string Name => "SequentialSoloTask";
    private bool isInterruptedTaskAFailure;

    public SequentialSoloTask(int priority, IEnumerable<ICitizenTask> tasks, bool isInterruptedTaskAFailure) : base(priority, tasks)
    {
        this.isInterruptedTaskAFailure = isInterruptedTaskAFailure;
    }

    public override ICitizenTask CloneTask()
    {
        return new SequentialSoloTask(Priority, subTasks, isInterruptedTaskAFailure);
    }

    public override void Start(ITaskSubmitter submitter)
    {
        submitter.AddCitizenTask(this);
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
    }

    public override void UpdateTask(CitizenEntity citizen, CitizenTaskContext context)
    {
        currentSubTask.UpdateTask(citizen, context);
    }

    protected override void OnSubTaskEnded(ICitizenTask task, TaskResult result)
    {
        task.OnTaskEnded -= OnSubTaskEnded;

        if(result == TaskResult.Failure)
        {
            Debug.LogWarning($"SubTask has failed: {task.Name}");
            EndTask(TaskResult.Failure);
            return;
        }

        if(isInterruptedTaskAFailure && result == TaskResult.Interrupted)
        {
            Debug.LogWarning($"SubTask has been interrupted and so failed: {task.Name}");
            EndTask(TaskResult.Failure);
            return;
        }

        ProcessNextTask();
    }

    public override bool CanBeDoneByCitizen(CitizenEntity entity)
    {
        return true;
    }
}
