using System;
using System.Collections.Generic;
using UnityEngine;

public class ResourceCollectionExecutor
{
    private readonly ResourceManager rm;
    private readonly ITaskSubmitter submitter;
    private readonly CivilizationStats stats;

    private readonly Dictionary<ICitizenTask, TaskData> pendingResourceRequests = new Dictionary<ICitizenTask, TaskData>();

    private struct TaskData
    {
        public ResourceGroup ResGroup;
        public float Pending;
    }

    public ResourceCollectionExecutor(ResourceManager rm, ITaskSubmitter submitter, CivilizationStats stats)
    {
        if (rm == null) throw new ArgumentNullException(nameof(rm));
        if (submitter == null) throw new ArgumentNullException(nameof(submitter));
        if (stats == null) throw new ArgumentNullException(nameof(stats));

        this.rm = rm;
        this.submitter = submitter;
        this.stats = stats;
    }

    public void Execute(ResourceGroup resGroup)
    {
        if (rm.GlobalResources.TryGetValue(resGroup, out ResourceManager.ResourceStats stat))
        {
            float max = stat.Max;
            float emptySpace = EmptySpace(max, stat.Pending, stat.Stored);
            while (emptySpace > 0)
            {
                int priority = 1;
                if (emptySpace > max * 0.95f)
                {
                    priority = 34;
                }
                else if (emptySpace > max * 0.75f)
                {
                    priority = 21;
                }
                else if (emptySpace > max * 0.5f)
                {
                    priority = 8;
                }
                else if (emptySpace > max * 0.25f)
                {
                    priority = 3;
                }

                GatherResourceTask gatherTask = new GatherResourceTask(resGroup, priority);
                StoreResourcesTask storeTask = new StoreResourcesTask();
                SequentialSoloTask seqTask = new SequentialSoloTask(priority, new List<ICitizenTask> { gatherTask, storeTask }, false);

                float pendingAmount = 10; //ide később majd a citizenek átlagából számított szám kell

                SubmitNewRequest(seqTask, resGroup, pendingAmount);
                emptySpace = EmptySpace(max, stat.Pending, stat.Stored);
            }
        }
    }

    private void SubmitNewRequest(ICitizenTask task, ResourceGroup resGroup, float pendingAmount)
    {
        task.OnTaskEnded += OnRequestEnded;
        TaskData newTaskData = new TaskData { ResGroup = resGroup, Pending = pendingAmount };
        pendingResourceRequests[task] = newTaskData;
        rm.AddResourceToPending(resGroup, pendingAmount);
        task.Start(submitter);
    }

    private void OnRequestEnded(ICitizenTask task, TaskResult result)
    {
        task.OnTaskEnded -= OnRequestEnded;
        if (pendingResourceRequests.TryGetValue(task, out TaskData value))
        {
            //Akárhogy ér véget a task, a pendinget ki kell szedni
            rm.RemoveResourceFromPending(value.ResGroup, value.Pending);
            pendingResourceRequests.Remove(task);
        }
    }

    private float EmptySpace(float max, float pending, float stored) => max - (pending + stored);
}
