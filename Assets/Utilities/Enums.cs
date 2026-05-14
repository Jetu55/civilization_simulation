public enum ResourceGroup { Wood, Metal, Stone, Food, Crystal }
public enum CitizenState { Idle, MovingToTarget, PerformingTask }
public enum CitizenTask { None, GatherResource, DroppingOffResources}
public enum BuildingType { MainBuilding, SettlementBuilding, Storage, Hospital, ResourceGenerator }
public enum TaskResult { Success, Interrupted, Failure }
public enum FPS { fps15 = 15, fps30 = 30, fps60 = 60 }