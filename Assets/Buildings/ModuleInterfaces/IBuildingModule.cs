using System.Collections.Generic;

public interface IBuildingModule : IExecutableEntity
{
    int GetCurrentWorkplacePriority(BuildingContext context);
    BuildingType BuildingType { get; }
    public string ToString();
    public void OnDestroy();
}

public interface IStorageModule : IBuildingModule, IResourceProvider, IResourceReciever
{
}

public interface IResourceGeneratorModule : IBuildingModule
{
}

public interface IHospitalModule : IBuildingModule
{
    float CurrentHealAmount { get; }
}
