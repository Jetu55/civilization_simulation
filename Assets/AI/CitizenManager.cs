using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

//Ez nem lesz monobehaviour
public class CitizenManager
{
    private List<CitizenEntity> citizens = new List<CitizenEntity>();
    private byte civilizationID = 0;

    private SpatialEntityRegistry entityRegistry;
    private GridSystem gridSystem;
    private IPathFinding pathFinding;
    private float gridSize;
    private GridEvents gridEvents;

    private PerformanceDebug performanceDebug = new PerformanceDebug(1000);

    private const int MAX_RESOURCE_SEARCH_ITERATIONS = 5;

    public CitizenManager(GridSystem gridSystem, SpatialEntityRegistry entityRegistry, float gridSize, GridEvents gridEvents, IPathFinding pathFinding)
    {
        if(gridSystem == null) throw new ArgumentNullException(nameof(gridSystem));
        if(entityRegistry == null) throw new ArgumentNullException(nameof(entityRegistry));

        this.gridSystem = gridSystem;
        this.entityRegistry = entityRegistry;
        this.gridSize = gridSize;
        this.gridEvents = gridEvents;

        this.pathFinding = pathFinding;

        /*
        buildingVisualizer.Init(gridEvents, gridSize);
        gridEvents.InvokeEntityAdded(new BuildingEntity(buildingData, new Vector2Int(50,50), 0));
        */
    }

    public IReadOnlyList<CitizenEntity> Citizens => citizens.AsReadOnly();

    public void AddCitizen(CitizenEntity citizen)
    {
        citizen.OwnerID = civilizationID;
        citizens.Add(citizen);
    }

    public void AddCitizens(List<CitizenEntity> list)
    {
        foreach(CitizenEntity citizen in list)
        {
            citizen.OwnerID = civilizationID;
            citizens.Add(citizen);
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
                    citizen.TargetResource = list[Random.Range(0, list.Count)];

                    Vector3 target3D = new Vector3(citizen.TargetResource.Position.x + 0.5f, 0, citizen.TargetResource.Position.y + 0.5f);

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
        if(citizen.TargetResource == null || citizen.TargetResource.IsDepleted)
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
        if (citizen.TargetResource == null || citizen.TargetResource.IsDepleted)
        {
            citizen.State = CitizenState.Idle;
            return;
        }

        float gatheredAmount = citizen.TargetResource.Gather();
        citizen.CarriedResourceAmount = Mathf.Min(citizen.CarriedResourceAmount + gatheredAmount, citizen.MaximumCarriedResourceAmount);

        if(citizen.TargetResource.IsDepleted)
        {
            gridEvents.InvokeEntityRemoved(citizen.TargetResource);
            citizen.TargetResource = null;
            citizen.CarriedResourceAmount = 0;
            citizen.State = CitizenState.Idle;
        }
        else if(citizen.CarriedResourceAmount == citizen.MaximumCarriedResourceAmount)
        {
            citizen.TargetResource = null;
            citizen.CarriedResourceAmount = 0;
            citizen.State = CitizenState.Idle;
        }
    }
}
