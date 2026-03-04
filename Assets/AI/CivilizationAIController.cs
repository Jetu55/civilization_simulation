using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;
using System;

public class CivilizationAIController : MonoBehaviour
{
    [SerializeField] private CitizenRaceSO race;
    [SerializeField] private int initialPopulation;

    private List<CitizenEntity> citizens = new List<CitizenEntity>();
    private SpatialEntityRegistry entityRegistry;
    private GridSystem gridSystem;
    private float gridSize;

    public void Init(GridSystem gridSystem, SpatialEntityRegistry entityRegistry, float gridSize)
    {
        if(gridSystem == null) throw new ArgumentNullException(nameof(gridSystem));
        if(entityRegistry == null) throw new ArgumentNullException(nameof(entityRegistry));

        this.gridSystem = gridSystem;
        this.entityRegistry = entityRegistry;
        this.gridSize = gridSize;

        SpawnInitialPopulation();
    }

    public IReadOnlyList<CitizenEntity> Citizens => citizens.AsReadOnly();

    private void Update()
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

    private void SpawnInitialPopulation()
    {
        for (int i = 0; i < initialPopulation; i++)
        {
            Vector3 spawnPos = new Vector3(200f + Random.Range(-25f, 25f), 0f, 200f + Random.Range(-25f, 25f));
            CitizenEntity newCitizen = new CitizenEntity(race, spawnPos);
            citizens.Add(newCitizen);
        }
    }
}
