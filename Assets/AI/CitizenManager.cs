using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

//Ez nem lesz monobehaviour
public class CitizenManager
{
    private List<CitizenEntity> citizens = new List<CitizenEntity>();
    private byte civilizationID;

    private SpatialEntityRegistry entityRegistry;
    private GridSystem gridSystem;
    private IPathFinding pathFinding;
    private float gridSize;
    private GridEvents gridEvents;

    private PerformanceDebug performanceDebug = new PerformanceDebug(20000);

    private const int MAX_RESOURCE_SEARCH_ITERATIONS = 5;

    public CitizenManager(GridSystem gridSystem, SpatialEntityRegistry entityRegistry, float gridSize, GridEvents gridEvents, IPathFinding pathFinding, byte id)
    {
        if(gridSystem == null) throw new ArgumentNullException(nameof(gridSystem));
        if(entityRegistry == null) throw new ArgumentNullException(nameof(entityRegistry));

        this.gridSystem = gridSystem;
        this.entityRegistry = entityRegistry;
        this.gridSize = gridSize;
        this.gridEvents = gridEvents;

        this.pathFinding = pathFinding;
        civilizationID = id;
    }

    public IReadOnlyList<CitizenEntity> Citizens => citizens.AsReadOnly();

    public void AddCitizen(CitizenEntity citizen)
    {
        AddNewCitizenToCivilization(citizen);
    }

    public void AddCitizens(List<CitizenEntity> list)
    {
        foreach(CitizenEntity citizen in list)
        {
            AddNewCitizenToCivilization(citizen);
        }
    }

    public void RemoveCitizen(CitizenEntity citizen)
    {
        citizens.Remove(citizen);
    }

    public void RemoveCitizens(List<CitizenEntity> list)
    {
        foreach (CitizenEntity citizen in list)
        {
            citizens.Remove(citizen);
        }
    }

    public void UpdateCitizens()
    {
        foreach(CitizenEntity citizen in citizens)
        {
            switch (citizen.State)
            {
                case CitizenState.Idle:
                    HandleIdleState(citizen);
                    break;
                case CitizenState.MovingToTarget:
                    HandleMovingState(citizen);
                    break;
                case CitizenState.PerformingTask:
                    HandlePerformingTask(citizen);
                    break;
            }
        }
    }

    private void HandleIdleState(CitizenEntity citizen)
    {
        //Debug.LogWarning("HandleIdleState + " + citizen.Task);
        if(citizen.Task != CitizenTask.DroppingOffResources)
        {
            for (int i = 0; i < MAX_RESOURCE_SEARCH_ITERATIONS; i++)
            {
                IEnumerable<ResourceEntity> enumer = entityRegistry.GetResources(citizen.WorldPosition, ResourceGroup.Wood, i);
                if (enumer != null)
                {
                    List<ResourceEntity> list = enumer.Where(r => gridSystem.GetNode(r.Position).OwnerID == civilizationID || gridSystem.GetNode(r.Position).OwnerID == 0).ToList();

                    if (list.Count > 0)
                    {
                        citizen.TargetEntity = list[Random.Range(0, list.Count)];

                        Vector3 target3D = new Vector3(citizen.TargetEntity.Position.x + 0.5f, 0, citizen.TargetEntity.Position.y + 0.5f);

                        performanceDebug.Start();
                        pathFinding.FillPath(citizen.Path, citizen.WorldPosition, target3D);
                        performanceDebug.End();

                        if (citizen.Path.Count > 0)
                        {
                            InitCitizenPath(citizen, CitizenState.MovingToTarget, CitizenTask.GatherResource);
                        }
                        break;
                    }
                }
            }
        }
        else
        {
            if(GetBuilding(citizen.WorldPosition, BuildingType.Storage, out BuildingEntity targetBuilding))
            {
                citizen.TargetEntity = targetBuilding;

                Vector3 target3D = new Vector3(citizen.TargetEntity.Position.x + 0.5f, 0, citizen.TargetEntity.Position.y + 0.5f);

                pathFinding.FillPath(citizen.Path, citizen.WorldPosition, target3D);

                if (citizen.Path.Count > 0)
                {
                    InitCitizenPath(citizen, CitizenState.MovingToTarget, CitizenTask.DroppingOffResources);
                }
            }
            else
            {
                ResetCitizenLogic(citizen);
            }
        }
    }

    private void HandleMovingState(CitizenEntity citizen)
    {
        //Debug.LogWarning("HandleMovingState");
        if (citizen.TargetEntity == null)
        {
            ResetCitizenLogic(citizen);
            return;
        }

        MoveCitizen(citizen);

        if ((citizen.WorldPosition - citizen.TargetWorldPosition).sqrMagnitude < 0.01f)
        {
            citizen.WorldPosition = citizen.TargetWorldPosition;

            citizen.CurrentPathIndex++;

            if (citizen.HasActivePath)
            {
                SetCiviliansNextTargetPos(citizen);
            }
            else
            {
                citizen.Path.Clear();
                citizen.CurrentPathIndex = -1;

                citizen.State = CitizenState.PerformingTask;
            }
        }
    }

    private void HandlePerformingTask(CitizenEntity citizen)
    {
        //Debug.LogWarning("HandlePerformingTask");
        switch (citizen.Task)
        {
            case CitizenTask.None:
                Debug.LogWarning("Citizen had no Task when entering PerformingTask");
                break;
            case CitizenTask.GatherResource:
                PerformGatherResource(citizen);
                break;
            case CitizenTask.DroppingOffResources:
                PerformDroppingOffResources(citizen);
                break;
        }
    }

    private void PerformGatherResource(CitizenEntity citizen)
    {
        //Debug.LogWarning("PerformGatherResource");
        Debug.LogWarning(citizen.TargetEntity.ToString());
        if (citizen.TargetEntity == null)
        {
            ResetCitizenLogic(citizen);
        }
        else
        {
            float before = citizen.CarriedResourceAmount;
            citizen.TargetEntity.Execute(citizen);
            float after = citizen.CarriedResourceAmount;

            if (citizen.CarriedResourceAmount >= citizen.MaximumCarriedResourceAmount || before == after)
            {
                citizen.TargetEntity = null;
                citizen.State = CitizenState.Idle;
                if(after > 0) citizen.Task = CitizenTask.DroppingOffResources;
                else citizen.Task = CitizenTask.None;
            }
        }
    }

    private void PerformDroppingOffResources(CitizenEntity citizen)
    {
        //Debug.LogWarning("PerformDroppingOffResources");
        if (citizen.TargetEntity == null)
        {
            ResetCitizenLogic(citizen);
        }
        else
        {
            citizen.TargetEntity.Execute(citizen);

            if (citizen.CarriedResourceAmount == 0)
            {
                ResetCitizenLogic(citizen);
            }
            else
            {
                ResetCitizenLogic(citizen);
                citizen.State = CitizenState.Idle;
                citizen.Task = CitizenTask.DroppingOffResources;
            }
        }
    }

    private bool GetBuilding(Vector3 pos, BuildingType buildingType, out BuildingEntity building, BuildingEntity buildingToIgnore = null)
    {
        for(int i = 0; i < MAX_RESOURCE_SEARCH_ITERATIONS; i++)
        {
            IEnumerable<BuildingEntity> enumer = entityRegistry.GetBuildings(pos, buildingType, i);
            if (enumer != null)
            {
                List<BuildingEntity> list = enumer.Where(x => x.OwnerID == civilizationID).ToList();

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

    private Vector3 GetTargetPosition(Vector2Int pos)
    {
        return new Vector3(pos.x + 0.5f, 0, pos.y + 0.5f);
    }

    private Vector3 GetTargetPosition(Vector3 pos)
    {
        return new Vector3(pos.x + 0.5f, 0, pos.z + 0.5f);
    }

    private Vector2Int GetGridPosition(Vector3 pos)
    {
        return new Vector2Int((int)pos.x, (int)pos.z);
    }

    private void SetCiviliansNextTargetPos(CitizenEntity citizen)
    {
        //Debug.Log("Civ Path: " + citizen.CurrentPathIndex + " / " + citizen.Path.Count);
        citizen.TargetWorldPosition = GetTargetPosition(citizen.Path[citizen.CurrentPathIndex]);
    }

    private void InitCitizenPath(CitizenEntity citizen, CitizenState state, CitizenTask task)
    {
        citizen.CurrentPathIndex = 0;
        SetCiviliansNextTargetPos(citizen);
        citizen.State = state;
        citizen.Task = task;
    }

    private void MoveCitizen(CitizenEntity citizen)
    {
        citizen.WorldPosition = Vector3.MoveTowards(
            citizen.WorldPosition,
            citizen.TargetWorldPosition,
            citizen.Race.BaseMovementSpeed * Time.deltaTime
        );
    }

    private void ResetCitizenLogic(CitizenEntity citizen)
    {
        citizen.Path.Clear();
        citizen.CurrentPathIndex = -1;
        citizen.TargetEntity = null;
        citizen.State = CitizenState.Idle;
        citizen.Task = CitizenTask.None;
    }

    private void AddNewCitizenToCivilization(CitizenEntity citizen)
    {
        citizen.OwnerID = civilizationID;
        citizen.State = CitizenState.Idle;
        citizens.Add(citizen);
    }
}
