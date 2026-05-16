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
        this.wm = wm ?? throw new ArgumentNullException(nameof(wm));
        this.submitter = submitter ?? throw new ArgumentNullException(nameof(submitter));
    }

    public void CreateWorkplaceTask((BuildingEntity, BuildingType) pair)
    {
        if (!wm.Workplaces.TryGetValue(pair, out var workplaceData)) return;
        for(int i = 0; i < workplaceData.RemainingSpace; i++)
        {
            if(pair.Item1.TryGetModuleWorkplacePriority(pair.Item2, out int priority))
            {
                if (priority <= 0) Debug.LogWarning($"WorkplaceAssignerExecutorban a munkahely priority {priority} ({pair.Item1.BuildingData.BuildingName}), ezt ki kéne szórni már a monitorban");
                WorkAtBuildingTask task = new WorkAtBuildingTask(pair.Item2, pair.Item1, priority);
                SubmitTask(task, pair);
            }
            else Debug.LogError($"Ilyen nem lehetne, nincs ilyen workplace module a BuildingEntityn\n {pair.Item1.BuildingData.BuildingName}");
        }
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
