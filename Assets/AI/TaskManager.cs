using System.Collections.Generic;
using UnityEngine;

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
        //forciklussal lehetne optimalizálni removeAt(i) miatt
        foreach (ICitizenTask task in citizenTasks)
        {
            if (!task.IsCompleted)
            {
                outTask = task;
                citizenTasks.Remove(task);
                return true;
            }
        }
        outTask = null;
        return false;
    }
}