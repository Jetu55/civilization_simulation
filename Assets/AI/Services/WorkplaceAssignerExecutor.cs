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

    //public void aCreateWorkplaceTask((BuildingEntity, BuildingType) pair)
    //{
    //    if (!wm.Workplaces.TryGetValue(pair, out var workplaceData)) return;
    //    for(int i = 0; i < workplaceData.RemainingSpace; i++)
    //    {
    //        if(pair.Item1.TryGetWorkplaceModuleWorkplacePriority(pair.Item2, out int priority))
    //        {
    //            if (priority == 0) Debug.LogWarning($"WorkplaceAssignerExecutorban a munkahely priority 0 ({pair.Item1.BuildingData.BuildingName}), ezt ki kéne szórni már a monitorban");
    //            if (priority < 0)
    //            {
    //                Debug.LogWarning($"WorkplaceAssignerExecutorban a munkahely priority negatív ({pair.Item1.BuildingData.BuildingName}), nincs elég anyag a használathoz.");
    //                continue;
    //            }
    //            WorkAtBuildingTask task = new WorkAtBuildingTask(pair.Item2, pair.Item1, priority);
    //            SubmitTask(task, pair);
    //        }
    //        else Debug.LogError($"Ilyen nem lehetne, nincs ilyen workplace module a BuildingEntityn\n {pair.Item1.BuildingData.BuildingName}");
    //    }
    //}

    public void CreateWorkplaceTask((BuildingEntity, BuildingType) pair)
    {
        if (!wm.Workplaces.TryGetValue(pair, out var workplaceData)) return;
        for (int i = 0; i < workplaceData.RemainingSpace; i++)
        {
            if(pair.Item1.TryGetModule(pair.Item2, out IWorkplaceModule module))
            {
                if (module.IsReadyForWorker())
                {
                    int prio = module.GetCurrentWorkplacePriority();
                    if (prio <= 0)
                    {
                        if (prio == 0) Debug.LogWarning($"WorkplaceAssignerExecutorban a munkahely priority 0 ({pair.Item1.BuildingData.BuildingName}), ezt ki kéne szórni már a monitorban");
                        if (prio < 0) Debug.LogWarning($"WorkplaceAssignerExecutorban a munkahely priority negatív ({pair.Item1.BuildingData.BuildingName}), nincs elég anyag a használathoz.");
                        continue;
                    }
                    module.PayUsageCost();
                    WorkAtBuildingTask task = new WorkAtBuildingTask(pair.Item2, pair.Item1, prio);
                    SubmitTask(task, pair);
                }
                else
                {
                    Debug.LogWarning($"Nincs elég anyag a használathoz.");
                    continue;
                }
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
