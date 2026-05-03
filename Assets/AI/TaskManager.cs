using System.Collections.Generic;
using UnityEngine;

public class TaskManager :ITaskSubmitter, ITaskProvider
{
    private List<ICitizenTask> citizenTasks = new List<ICitizenTask>();

    public void AddCitizenTask(ICitizenTask task)
    {
        //Debug.LogError("sdfsdf");
        citizenTasks.Add(task);
        citizenTasks.Sort((a, b) => b.Priority.CompareTo(a.Priority));
    }
    public bool TryGetNextCitizenTask(CitizenEntity citizen, out ICitizenTask outTask)
    {
        for (int i = 0; i < citizenTasks.Count; i++)
        {
            ICitizenTask task = citizenTasks[i];
            if(!task.IsCompleted && task.CanBeDoneByCitizen(citizen))
            {
                outTask = task;
                citizenTasks.RemoveAt(i);
                return true;
            }
        }
        outTask = null;
        return false;
    }
}