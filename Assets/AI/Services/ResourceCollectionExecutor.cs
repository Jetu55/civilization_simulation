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
            StorageLevel storageLevel = rm.GetStorageLevel(resGroup);

            if ((int)storageLevel >= (int)StorageLevel.LT50) return true;

            if (!TryGetResourcesInAroundTerritoryExpanders(resGroup, out List<ResourceEntity> resources)) return false;
            if (!bm.Queries.TryGetBuilding(BuildingType.Storage, out BuildingEntity building))
            {
                Debug.LogError("Nem talált storaget a ResourceCollectionExecutor, ilyen elvileg nem lehet, mert mindenképp meg kéne találnia a MainBuildinget!");
                return false;
            }

            while ((int)storageLevel < (int)StorageLevel.LT50)
            {
                int priority = 1;
                switch(storageLevel)
                {
                    case StorageLevel.LT10:
                        priority = Priorities.RCP_LT10;
                        break;
                    case StorageLevel.LT20:
                        priority = Priorities.RCP_LT20;
                        break;
                    case StorageLevel.LT30:
                        priority = Priorities.RCP_LT30;
                        break;
                    case StorageLevel.LT40:
                        priority = Priorities.RCP_LT40;
                        break;
                }

                ResourceEntity resource = resources[Random.Range(0, resources.Count)];
                GatherResourceTask gatherTask = new GatherResourceTask(resGroup, priority, resource);
                StoreResourcesTask storeTask = new StoreResourcesTask(building);
                SequentialSoloTask seqTask = new SequentialSoloTask(priority, new List<ICitizenTask> { gatherTask, storeTask }, false);

                float pendingAmount = stats.GetAverageCarryCapacity(); //ide később majd a citizenek átlagából számított szám kell

                SubmitNewRequest(seqTask, resGroup, pendingAmount);
                storageLevel = rm.GetStorageLevel(resGroup);
            }
            return true;
        }
        Debug.LogError("Nincs ilyen bejegyzés a rm.GlobalResourceban, nem lehet ilyen!");
        return false;
    }

    private void SubmitNewRequest(ICitizenTask task, ResourceGroup resGroup, float pendingAmount)
    {
        task.TaskEnded += OnRequestEnded;
        TaskData newTaskData = new TaskData { ResGroup = resGroup, Pending = pendingAmount };
        pendingResourceRequests[task] = newTaskData;
        rm.AddResourceToPending(resGroup, pendingAmount);
        task.Start(submitter);
    }

    private void OnRequestEnded(ICitizenTask task, TaskResult result)
    {
        task.TaskEnded -= OnRequestEnded;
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

    private bool TryGetResource(ResourceGroup targetGroup, Vector3 pos, out List<ResourceEntity> resources)
    {
        using (PerformanceLogger.Sample("SpatialEntityRegistry.GetEntities"))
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
    }
}
