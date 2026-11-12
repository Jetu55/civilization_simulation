using UnityEngine;

static class CitizenSpawner
{
    public static CitizenEntity SpawnCitizen(Civilization civ, Vector3 spawnPos)
    {
        return new CitizenEntity(civ.Data.RaceSO, civ.CivCombinedBonus, civ.LocalEvents, spawnPos, civ.Data.ID);
    }
}