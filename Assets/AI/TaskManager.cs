using System;
using System.Collections.Generic;

public class TaskManager :ITaskSubmitter, ITaskProvider
{
    private List<ICitizenTask> citizenTasks = new List<ICitizenTask>();
    private List<ICivilizationTask> civilizationTasks = new List<ICivilizationTask>();

    public void AddCitizenTask(ICitizenTask task)
    {
        citizenTasks.Add(task);
        citizenTasks.Sort((a, b) => b.Priority.CompareTo(a.Priority));
    }

    public void AddCivilizationTask(ICivilizationTask task)
    {
        civilizationTasks.Add(task);
        civilizationTasks.Sort((a, b) => b.Priority.CompareTo(a.Priority));
    }

    public bool TryGetNextCitizenTask(CitizenEntity citizen, out ICitizenTask outTask)
    {
        if(TryGetNextTask(citizenTasks, task => !task.IsCompleted && task.CanBeDoneByCitizen(citizen), out outTask))
        {
            return true;
        }
        outTask = null;
        return false;
    }

    public bool TryGetNextCivilizationTask(out ICivilizationTask outTask)
    {
        if(TryGetNextTask(civilizationTasks, task => !task.IsCompleted, out outTask))
        {
            return true;
        }
        outTask = null;
        return false;
    }

    private bool TryGetNextTask<T>(List<T> list, Func<T, bool> canDoTask, out T outTask) where T : ITask
    {
        for (int i = 0; i < list.Count; i++)
        {
            T task = list[i];
            if (canDoTask(task))
            {
                outTask = task;
                list.RemoveAt(i);
                return true;
            }
        }
        outTask = default(T);
        return false;
    }
}