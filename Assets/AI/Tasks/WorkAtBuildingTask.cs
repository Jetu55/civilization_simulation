using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class WorkAtBuildingTask : ICitizenTask
{
    public int Priority { get; private set; }
    public bool IsCompleted { get; private set; }
    public event Action<ICitizenTask, TaskResult> OnTaskEnded;

    private BuildingType type;
    private BuildingEntity building;
    private IBuildingModule module;

    private float workTime;
    private float finishTime;

    private bool isPathGenerated = false;
    private bool firstStart = true;

    public WorkAtBuildingTask(BuildingType type, int priority, BuildingEntity building = null, IBuildingModule module = null, float workTime = 10f)
    {
        this.type = type;
        this.building = building;
        this.module = module;
        Priority = priority;
        this.workTime = workTime;

        IsCompleted = false;
    }

    public ICitizenTask CloneTask()
    {
        return new WorkAtBuildingTask(type, Priority, building, module);
    }

    public void Start(ITaskSubmitter submitter)
    {
        submitter.AddCitizenTask(this);
    }

    public void UpdateTask(CitizenEntity citizen, CitizenTaskContext context)
    {
        if (IsCompleted) return;

        if(building == null || !building.IsValid)
        {
            if(building != null && !building.IsValid)
            {
                EndTask(TaskResult.Interrupted);
                return;
            }

            if(!TryGetBuilding(citizen.WorldPosition, type, out building, context))
            {
                EndTask(TaskResult.Failure);
                return;
            }

            if(!building.TryGetModule(type, out module))
            {
                EndTask(TaskResult.Failure);
                return;
            }

            isPathGenerated = false;
        }

        if(!isPathGenerated)
        {
            context.PathFinding.FillPath(citizen.Path, citizen.PathChanged, citizen.WorldPosition, building.InteractPosition);
            isPathGenerated = true;
        }

        if(!citizen.HasReachedTarget)
        {
            citizen.MoveAlongPath();
            return;
        }
        else
        {
            if (firstStart) InitFirstStart();
            module.Execute(citizen);
            if (Time.realtimeSinceStartup > finishTime)
            {
                EndTask(TaskResult.Success);
                return;
            }
        }
    }

    private bool TryGetBuilding(Vector3 pos, BuildingType buildingType, out BuildingEntity building, CitizenTaskContext context)
    {
        for (int i = 0; i < context.MaxSearchIterations; i++)
        {
            IEnumerable<BuildingEntity> enumer = context.SpatialEntityRegistry.GetBuildings(pos, buildingType, i);
            if (enumer != null)
            {
                List<BuildingEntity> list = enumer.Where(x => x.OwnerID == context.CivID).ToList();

                if (list.Count > 0)
                {
                    building = list[Random.Range(0, list.Count)];
                    return true;
                }
            }
        }
        building = null;
        return false;
    }

    public void Cancel()
    {
        IsCompleted = true;
        building = null;
        module = null;

        EndTask(TaskResult.Interrupted);
    }

    public void EndTask(TaskResult result)
    {
        IsCompleted = true;
        OnTaskEnded?.Invoke(this, result);
    }

    public bool CanBeDoneByCitizen(CitizenEntity citizen)
    {
        return true;
    }

    private void InitFirstStart()
    {
        finishTime = Time.realtimeSinceStartup + workTime;
    }
}
