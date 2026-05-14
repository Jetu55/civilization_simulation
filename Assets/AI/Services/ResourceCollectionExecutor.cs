using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class ResourceCollectionExecutor
{
    private readonly ResourceManager rm;
    private readonly BuildingManager bm;
    private readonly ITaskSubmitter submitter;
    private readonly CivilizationStatManager stats;
    private readonly byte CivID;
    private readonly SpatialEntityRegistry entityRegistry;
    private readonly GridSystem gridSystem;

    private readonly Dictionary<ICitizenTask, TaskData> pendingResourceRequests = new Dictionary<ICitizenTask, TaskData>();
    const float MAX_ITERATION_RADIUS = 2;

    private struct TaskData
    {
        public ResourceGroup ResGroup;
        public float Pending;
    }

    public ResourceCollectionExecutor(ResourceManager rm, ITaskSubmitter submitter, CivilizationStatManager stats,
        byte civID, SpatialEntityRegistry entityRegistry, BuildingManager bm, GridSystem gridSystem)
    {
        if (rm == null) throw new ArgumentNullException(nameof(rm));
        if (submitter == null) throw new ArgumentNullException(nameof(submitter));
        if (stats == null) throw new ArgumentNullException(nameof(stats));
        if (entityRegistry == null) throw new ArgumentNullException(nameof(entityRegistry));
        if (bm == null) throw new ArgumentNullException(nameof(bm));
        if (gridSystem == null) throw new ArgumentNullException(nameof(gridSystem));

        this.rm = rm;
        this.submitter = submitter;
        this.stats = stats;
        CivID = civID;
        this.entityRegistry = entityRegistry;
        this.bm = bm;
        this.gridSystem = gridSystem;
    }

    public bool TryExecute(ResourceGroup resGroup)
    {
        if (rm.GlobalResources.TryGetValue(resGroup, out ResourceManager.ResourceStats stat))
        {
            float max = stat.MaxStorage;
            float emptySpace = EmptySpace(max, stat.PendingResources, stat.Stored);

            if (emptySpace <= 0) return true;

            if (!TryGetResourcesInAroundTerritoryExpanders(resGroup, out List<ResourceEntity> resources)) return false;
            if (!TryGetStorageInAroundTerritoryExpanders(out BuildingEntity building)) return false;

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

                ResourceEntity resource = resources[Random.Range(0, resources.Count)];
                GatherResourceTask gatherTask = new GatherResourceTask(resGroup, priority, resource);
                StoreResourcesTask storeTask = new StoreResourcesTask(building);
                SequentialSoloTask seqTask = new SequentialSoloTask(priority, new List<ICitizenTask> { gatherTask, storeTask }, false);

                float pendingAmount = 10; //ide később majd a citizenek átlagából számított szám kell

                SubmitNewRequest(seqTask, resGroup, pendingAmount);
                emptySpace = EmptySpace(max, stat.PendingResources, stat.Stored);
            }
            return true;
        }
        return false;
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

    private bool TryGetResourcesInAroundTerritoryExpanders(ResourceGroup resGroup, out List<ResourceEntity> resources)
    {
        foreach(BuildingEntity expander in bm.Queries.GetTerritoryExpandersShuffled())
        {
            Vector3 pos = new Vector3(expander.Position.x, 0, expander.Position.y);
            if(TryGetResource(resGroup, pos, out resources))
            {
                return true;
            }
        }
        resources = null;
        return false;
    }

    private bool TryGetStorageInAroundTerritoryExpanders(out BuildingEntity building)
    {
        foreach (BuildingEntity expander in bm.Queries.GetTerritoryExpandersShuffled())
        {
            Vector3 pos = new Vector3(expander.Position.x, 0, expander.Position.y);
            if (bm.Queries.TryGetBuilding(BuildingType.Storage, out building))
            {
                return true;
            }
        }
        building = null;
        return false;
    }

    private bool TryGetResource(ResourceGroup targetGroup, Vector3 pos, out List<ResourceEntity> resources)
    {
        for (int i = 0; i <= MAX_ITERATION_RADIUS; i++)
        {
            IEnumerable<ResourceEntity> enumer = entityRegistry.GetResources(pos, targetGroup, i);
            if (enumer != null)
            {
                List<ResourceEntity> list = enumer.Where(r => gridSystem.GetNode(r.Position).OwnerID == CivID || gridSystem.GetNode(r.Position).OwnerID == 0).ToList();

                if (list.Count > 0)
                {
                    resources = list;
                    return true;
                }
            }
        }
        resources = null;
        return false;
    }

    private float EmptySpace(float max, float pending, float stored) => max - (pending + stored);
}
