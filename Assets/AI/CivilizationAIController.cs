using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class CivilizationAIController : MonoBehaviour
{
    [SerializeField] private CitizenRaceSO race;
    [SerializeField] private int initialPopulation;

    private List<CitizenEntity> citizens = new List<CitizenEntity>();
    private SpatialEntityRegistry entityRegistry;
    private GridSystem gridSystem;
    private IPathFinding pathFinding;
    private float gridSize;

    private PerformanceDebug performanceDebug = new PerformanceDebug(1000);

    private const int MAX_RESOURCE_SEARCH_ITERATIONS = 5;

    public void Init(GridSystem gridSystem, SpatialEntityRegistry entityRegistry, float gridSize)
    {
        if(gridSystem == null) throw new ArgumentNullException(nameof(gridSystem));
        if(entityRegistry == null) throw new ArgumentNullException(nameof(entityRegistry));

        this.gridSystem = gridSystem;
        this.entityRegistry = entityRegistry;
        this.gridSize = gridSize;

        pathFinding = new GreedyPathFinding(gridSystem);

        SpawnInitialPopulation();
    }

    public IReadOnlyList<CitizenEntity> Citizens => citizens.AsReadOnly();

    private void Update()
    {
        performanceDebug.Start();
        foreach (CitizenEntity citizen in citizens)
        {
            if(!citizen.IsMoving)
            {
                citizen.IsMoving = true;
                int i = 0;
                while (i < MAX_RESOURCE_SEARCH_ITERATIONS)
                {
                    IEnumerable<ResourceEntity> enumer = entityRegistry.GetResources(citizen.WorldPosition, ResourceGroup.Wood, i);
                    if (enumer != null)
                    {
                        List<ResourceEntity> list = enumer.ToList();
                        Vector2Int resourcePos = list[Random.Range(0, list.Count)].Position;
                        Vector3 target3D = new Vector3(resourcePos.x+0.5f, 0, resourcePos.y+0.5f);

                        pathFinding.FillPath(citizen.Path, citizen.WorldPosition, target3D);
                        //foreach (Vector3 pos in citizen.Path)
                        //{
                        //    Debug.DrawLine(pos + Vector3.up * 0.1f, pos + Vector3.up * 0.5f, Color.red, 10f);
                        //}

                        if (citizen.Path.Count > 0)
                        {
                            citizen.CurrentPathIndex = 0;
                            citizen.TargetWorldPosition = citizen.Path[citizen.CurrentPathIndex];
                            citizen.IsMoving = true;
                        }
                        break;
                    }
                    i++;
                }
                
            }
            else
            {
                citizen.WorldPosition = Vector3.MoveTowards(
                    citizen.WorldPosition,
                    citizen.TargetWorldPosition,
                    citizen.Race.BaseMovementSpeed * Time.deltaTime
                );

                if ((citizen.WorldPosition - citizen.TargetWorldPosition).sqrMagnitude < 0.01f)
                {
                    citizen.WorldPosition = citizen.TargetWorldPosition;

                    citizen.CurrentPathIndex++;

                    if(citizen.HasActivePath)
                    {
                        citizen.TargetWorldPosition = citizen.Path[citizen.CurrentPathIndex];
                    }
                    else
                    {
                        citizen.IsMoving = false;
                        citizen.Path.Clear();
                        citizen.CurrentPathIndex = -1;
                    }
                }
            }
        }
        performanceDebug.End();
    }

    private void SpawnInitialPopulation()
    {
        for (int i = 0; i < initialPopulation; i++)
        {
            Vector3 spawnPos = new Vector3(200f + Random.Range(-25f, 25f), 0f, 200f + Random.Range(-25f, 25f));
            CitizenEntity newCitizen = new CitizenEntity(race, spawnPos);
            citizens.Add(newCitizen);
        }
    }

    private void BasicAIMover()
    {
        foreach (CitizenEntity citizen in citizens)
        {
            if (!citizen.IsMoving)
            {
                if (Random.value < 0.01f)
                {
                    Vector2Int randomDir = new Vector2Int(Random.Range(-20, 20), Random.Range(-20, 20));
                    if (randomDir != Vector2Int.zero)
                    {
                        Vector2Int nextGridPos = citizen.GridPosition + randomDir;

                        if (nextGridPos.x >= 0 && nextGridPos.x < gridSystem.Width &&
                            nextGridPos.y >= 0 && nextGridPos.y < gridSystem.Height)
                        {
                            citizen.TargetWorldPosition = new Vector3(nextGridPos.x * gridSize, 0, nextGridPos.y * gridSize);
                            citizen.IsMoving = true;
                        }
                    }
                }
            }
            else
            {
                citizen.WorldPosition = Vector3.MoveTowards(
                    citizen.WorldPosition,
                    citizen.TargetWorldPosition,
                    citizen.Race.BaseMovementSpeed * Time.deltaTime
                );

                if (Vector3.Distance(citizen.WorldPosition, citizen.TargetWorldPosition) < 0.01f)
                {
                    citizen.WorldPosition = citizen.TargetWorldPosition;
                    citizen.IsMoving = false;
                }
            }
        }
    }
}
