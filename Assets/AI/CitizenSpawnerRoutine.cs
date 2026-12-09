using UnityEngine;

public class CitizenSpawnerRoutine : IRoutine
{
    readonly CitizenRaceSO raceSO;
    readonly CivilizationCombinedBonus civCombinedBonus;
    readonly LocalCivilizationEvents localEvents;
    readonly Vector3 spawnPos;
    readonly byte civId;
    public float RunFrequency => 60f;

    public CitizenSpawnerRoutine(CitizenRaceSO raceSO, CivilizationCombinedBonus civCombinedBonus, LocalCivilizationEvents localEvents,
        Vector3 spawnPos, byte civId)
    {
        this.raceSO = raceSO;
        this.civCombinedBonus = civCombinedBonus;
        this.localEvents = localEvents;
        this.spawnPos = spawnPos;
        this.civId = civId;
    }

    public void RunRoutine()
    {
        float spawnRate = civCombinedBonus.CivilizationBonus.Value.CitizenSpawnRate;

        int guaranteedCitizens = Mathf.FloorToInt(spawnRate);
        float chanceForExtra = spawnRate - guaranteedCitizens;

        for(int i = 0; i < guaranteedCitizens; i++)
        {
            AddCitizen();
        }
        if(Random.Range(0f, 1f) < chanceForExtra)
        {
            AddCitizen();
        }
    }

    public void AddCitizen()
    {
        new CitizenEntity(raceSO, civCombinedBonus, localEvents, spawnPos, civId);
    }
}