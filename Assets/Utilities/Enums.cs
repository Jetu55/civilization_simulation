using System;

public enum ResourceGroup { Wood, Metal, Stone, Food, Crystal }
public enum CitizenState { Idle, MovingToResource, GatheringResource, DroppingOfResource, MovingToStorage, GettingStorageBuilding }

[Flags]
public enum BuildingService
{
    None = 0,
    TownHall = 1,
    Storage = 2,
    Hospital = 4
}