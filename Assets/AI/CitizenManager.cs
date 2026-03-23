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

    private PerformanceDebug performanceDebug = new PerformanceDebug(1);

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
        performanceDebug.Start();
        foreach(CitizenEntity citizen in citizens)
        {
            switch (citizen.State)
            {
                case CitizenState.Idle:
                    HandleIdleState(citizen);
                    break;
                case CitizenState.MovingToResource:
                    HandleMovingState(citizen);
                    break;
                case CitizenState.GatheringResource:
                    HandleResourceGatheringState(citizen);
                    break;
                case CitizenState.GettingStorageBuilding:
                    HandleGettingStorage(citizen);
                    break;
                case CitizenState.MovingToStorage:
                    HandleMovingToStorage(citizen);
                    break;
                case CitizenState.DroppingOfResource:
                    HandleDroppingOfResources(citizen);
                    break;
            }
        }
        performanceDebug.End();
    }

    private void HandleIdleState(CitizenEntity citizen)
    {
        for (int i = 0; i < MAX_RESOURCE_SEARCH_ITERATIONS; i++)
        {
            IEnumerable<ResourceEntity> enumer = entityRegistry.GetResources(citizen.WorldPosition, ResourceGroup.Wood, i);
            if (enumer != null)
            {
                List<ResourceEntity> list = enumer.Where(res => { return true; }).ToList();

                if(list.Count > 0)
                {
                    citizen.TargetEntity = list[Random.Range(0, list.Count)];

                    Vector3 target3D = new Vector3(citizen.TargetEntity.Position.x + 0.5f, 0, citizen.TargetEntity.Position.y + 0.5f);

                    pathFinding.FillPath(citizen.Path, citizen.WorldPosition, target3D);

                    if (citizen.Path.Count > 0)
                    {
                        citizen.CurrentPathIndex = 0;
                        citizen.TargetWorldPosition = citizen.Path[citizen.CurrentPathIndex];
                        citizen.State = CitizenState.MovingToResource;
                    }
                    break;
                }
            }
        }
    }

    private void HandleMovingState(CitizenEntity citizen)
    {
        if(citizen.TargetEntity == null)
        {
            citizen.Path.Clear();
            citizen.CurrentPathIndex = -1;
            citizen.State = CitizenState.Idle;
            return;
        }

        citizen.WorldPosition = Vector3.MoveTowards(
                    citizen.WorldPosition,
                    citizen.TargetWorldPosition,
                    citizen.Race.BaseMovementSpeed * Time.deltaTime
                );

        if ((citizen.WorldPosition - citizen.TargetWorldPosition).sqrMagnitude < 0.01f)
        {
            citizen.WorldPosition = citizen.TargetWorldPosition;

            citizen.CurrentPathIndex++;

            if (citizen.HasActivePath)
            {
                citizen.TargetWorldPosition = citizen.Path[citizen.CurrentPathIndex];
            }
            else
            {
                citizen.Path.Clear();
                citizen.CurrentPathIndex = -1;

                citizen.State = CitizenState.GatheringResource;
            }
        }
    }

    private void HandleResourceGatheringState(CitizenEntity citizen)
    {
        ResourceEntity resource = citizen.TargetEntity as ResourceEntity;

        if (resource == null)
        {
            citizen.State = CitizenState.Idle;
            return;
        }

        float gatheredAmount = resource.Gather();
        citizen.CarriedResourceAmount = Mathf.Min(citizen.CarriedResourceAmount + gatheredAmount, citizen.MaximumCarriedResourceAmount);

        if(resource.IsDepleted)
        {
            gridEvents.InvokeEntityRemoved(citizen.TargetEntity);
            citizen.TargetEntity = null;
            citizen.CarriedResourceAmount = 0;
            citizen.State = CitizenState.GettingStorageBuilding;
        }
        else if(citizen.CarriedResourceAmount == citizen.MaximumCarriedResourceAmount)
        {
            citizen.TargetEntity = null;
            citizen.CarriedResourceAmount = 0;
            citizen.State = CitizenState.GettingStorageBuilding;
        }
    }

    private void HandleGettingStorage(CitizenEntity citizen)
    {
        //Debug.Log("HENDLE GETTING STORAGE");
        if(GetBuilding(citizen.WorldPosition, typeof(IStorageModule), out BuildingEntity targetBuilding))
        {
            citizen.TargetEntity = targetBuilding;
            pathFinding.FillPath(citizen.Path, citizen.WorldPosition, GetTargetPosition(citizen.TargetEntity.Position));

            if (citizen.Path.Count > 0)
            {
                citizen.CurrentPathIndex = 0;
                citizen.TargetWorldPosition = citizen.Path[citizen.CurrentPathIndex];
                citizen.State = CitizenState.MovingToStorage;
            }
        }
        else
        {
            citizen.State = CitizenState.Idle;
        }
    }

    private void HandleMovingToStorage(CitizenEntity citizen)
    {
        //Debug.Log("HENDLE MOVING TO STORAGE");
        if (citizen.TargetEntity == null)
        {
            citizen.Path.Clear();
            citizen.CurrentPathIndex = -1;
            citizen.State = CitizenState.Idle;
            return;
        }

        citizen.WorldPosition = Vector3.MoveTowards(
                    citizen.WorldPosition,
                    citizen.TargetWorldPosition,
                    citizen.Race.BaseMovementSpeed * Time.deltaTime
                );

        if ((citizen.WorldPosition - citizen.TargetWorldPosition).sqrMagnitude < 0.01f)
        {
            citizen.WorldPosition = citizen.TargetWorldPosition;

            citizen.CurrentPathIndex++;

            if (citizen.HasActivePath)
            {
                citizen.TargetWorldPosition = citizen.Path[citizen.CurrentPathIndex];
            }
            else
            {
                citizen.Path.Clear();
                citizen.CurrentPathIndex = -1;

                citizen.State = CitizenState.DroppingOfResource;
            }
        }
    }

    private void HandleDroppingOfResources(CitizenEntity citizen)
    {
        BuildingEntity building = citizen.TargetEntity as BuildingEntity;
        if (building == null)
        {
            citizen.State = CitizenState.Idle;
            return;
        }

        if (building.TryGetModule(out IStorageModule storage))
        {
            citizen.CarriedResourceAmount = storage.AddResource(citizen.CarriedResourceAmount);

            if (citizen.CarriedResourceAmount == 0)
            {
                citizen.State = CitizenState.Idle;
            }
            else
            {
                citizen.State = CitizenState.GettingStorageBuilding;
            }
        }
    }

    private bool GetBuilding(Vector3 pos, Type buildingType, out BuildingEntity building, BuildingEntity buildingToIgnore = null)
    {
        for(int i = 0; i < MAX_RESOURCE_SEARCH_ITERATIONS; i++)
        {
            IEnumerable<BuildingEntity> enumer = entityRegistry.GetBuildings(pos, buildingType, i);
            if (enumer != null)
            {
                List<BuildingEntity> list = enumer.Where(x => x.OwnerID == civilizationID && x != buildingToIgnore).ToList();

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

    private void AddNewCitizenToCivilization(CitizenEntity citizen)
    {
        citizen.OwnerID = civilizationID;
        citizen.State = CitizenState.Idle;
        citizens.Add(citizen);
    }
}
