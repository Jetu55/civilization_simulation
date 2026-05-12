using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class WorkplaceAssignerExecutor
{
    private Dictionary<ICitizenTask, (BuildingEntity, BuildingType)> TaskBuildingPair = new Dictionary<ICitizenTask, (BuildingEntity, BuildingType)>();
    WorkplaceManager wm;
    ITaskSubmitter submitter;

    public WorkplaceAssignerExecutor(WorkplaceManager wm, ITaskSubmitter submitter)
    {
        if (wm == null) throw new ArgumentNullException(nameof(wm));
        if (submitter == null) throw new ArgumentNullException(nameof(submitter));

        this.wm = wm;
        this.submitter = submitter;
    }

    public void CreateWorkplaceTask((BuildingEntity, BuildingType) pair)
    {
        WorkAtBuildingTask task = new WorkAtBuildingTask(pair.Item2, pair.Item1, 1);
        SubmitTask(task, pair);
    }

    private void SubmitTask(ICitizenTask task, (BuildingEntity, BuildingType) pair)
    {
        task.OnTaskEnded += OnTaskEnded;
        TaskBuildingPair[task] = pair;
        wm.AddWorker(pair);
        task.Start(submitter);
    }

    private void OnTaskEnded(ICitizenTask task, TaskResult result)
    {
        task.OnTaskEnded -= OnTaskEnded;

        if(!TaskBuildingPair.TryGetValue(task, out (BuildingEntity, BuildingType) pair))
        {
            Debug.LogError("Ilyen nem lehetne. Nincs benne a task a Dictionaryben WorkplaceAssignerExecutor");
        }

        wm.RemoveWorker(pair);
        TaskBuildingPair.Remove(task);
    }
}
