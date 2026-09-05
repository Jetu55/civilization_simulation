using UnityEngine;

public class CitizenSpawnerRoutine : IRoutine
{
    private CitizenRaceSO race;
    private CivilizationCombinedBonus civCombinedBonus;
    private LocalCivilizationEvents localEvents;
    private Vector3 spawnPos;
    private byte civId;
    public float RunFrequency => 5f;

    int TESTCOUNTER = 0;

    public CitizenSpawnerRoutine(CitizenRaceSO raceSO, CivilizationCombinedBonus civCombinedBonus, LocalCivilizationEvents localEvents,
        Vector3 spawnPos, byte civId)
    {
        this.race = raceSO;
        this.civCombinedBonus = civCombinedBonus;
        this.localEvents = localEvents;
        this.spawnPos = spawnPos;
        this.civId = civId;
    }

    public void RunRoutine()
    {
        float spawnRate = civCombinedBonus.CivBonusData.CitizenSpawnRate;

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
        TESTCOUNTER++;
        CitizenEntity newCitizen = new CitizenEntity(race, civCombinedBonus, localEvents, spawnPos, civId);
        Debug.LogWarning($"CitizenAdded {TESTCOUNTER}");
    }
}