using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class WorkplaceAssignerExecutor
{
    private Dictionary<ICitizenTask, BuildingType> TaskBuildingPair = new Dictionary<ICitizenTask, BuildingType>();
    WorkplaceManager wm;
    ITaskSubmitter submitter;

    public WorkplaceAssignerExecutor(WorkplaceManager wm, ITaskSubmitter submitter)
    {
        if (wm == null) throw new ArgumentNullException(nameof(wm));
        if (submitter == null) throw new ArgumentNullException(nameof(submitter));

        this.wm = wm;
        this.submitter = submitter;
    }

    public void CreateWorkplaceTask(BuildingType type)
    {
        WorkAtBuildingTask task = new WorkAtBuildingTask(type, 1);
        SubmitTask(task, type);
    }

    private void SubmitTask(ICitizenTask task, BuildingType type)
    {
        task.OnTaskEnded += OnTaskEnded;
        TaskBuildingPair[task] = type;
        wm.AddWorker(type);
        task.Start(submitter);
    }

    private void OnTaskEnded(ICitizenTask task, TaskResult result)
    {
        task.OnTaskEnded -= OnTaskEnded;

        if(!TaskBuildingPair.TryGetValue(task, out BuildingType type))
        {
            Debug.LogError("Ilyen nem lehetne. Nincs benne a task a Dictionaryben WorkplaceAssignerExecutor");
        }

        wm.RemoveWorker(type);
        TaskBuildingPair.Remove(task);
    }
}
