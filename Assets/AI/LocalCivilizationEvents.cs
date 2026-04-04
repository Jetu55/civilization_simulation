using System;

public class LocalCivilizationEvents
{
    public event Action<BuildingEntity> BuildingDestroyed;
    public void InvokeBuildingDestroyed(BuildingEntity building)
    {
        BuildingDestroyed?.Invoke(building);
    }
}
