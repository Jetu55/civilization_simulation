using System.Collections.Generic;

public class SequentialTask : ICitizenTask
{
    public int Priority { get; private set; }
    public bool IsCompleted { get; private set; }

    private Queue<ICitizenTask> subTasks = new Queue<ICitizenTask>();
    private ICitizenTask currentSubTask;

    public SequentialTask(int priority, IEnumerable<ICitizenTask> tasks)
    {
        Priority = priority;
        foreach (ICitizenTask task in tasks)
        {
            subTasks.Enqueue(task);
        }
        IsCompleted = false;
    }

    public void UpdateTask(CitizenEntity citizen, CitizenTaskContext context)
    {
        if (IsCompleted) return;

        if(currentSubTask == null)
        {
            if(subTasks.Count > 0)
            {
                currentSubTask = subTasks.Dequeue();
            }
            else
            {
                Complete();
                return;
            }
        }

        currentSubTask.UpdateTask(citizen, context);
        if (currentSubTask.IsCompleted)
        {
            currentSubTask = null;
        }
    }

    public void Cancel()
    {
        IsCompleted = true;
        if (currentSubTask != null)
        {
            currentSubTask.Cancel();
            currentSubTask = null;
        }
        subTasks.Clear();
    }

    public void Complete()
    {
        Cancel();
    }
}
