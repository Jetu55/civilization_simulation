public enum ResourceGroup { Wood, Metal, Stone, Food, Crystal }
public enum CitizenState { Idle, MovingToTarget, PerformingTask }
public enum CitizenTask { None, GatherResource, DroppingOffResources}
public enum BuildingType { MainBuilding, SettlementBuilding, Storage, Hospital, ResourceGenerator }
public enum TaskResult { Success, Interrupted, Failure }
public enum FPS { fps15 = 15, fps30 = 30, fps60 = 60 }
/// <summary>
/// The amount of storage capacity filled, eg.: LT10 => lower than 10 percent...
/// </summary>
public enum StorageLevel { LT10 = 0, LT20 = 1, LT30 = 2, LT40 = 3, LT50 = 4, LT60 = 5, LT70 = 6, LT80 = 7, LT90 = 8, LT100 = 9, Max = 10}


