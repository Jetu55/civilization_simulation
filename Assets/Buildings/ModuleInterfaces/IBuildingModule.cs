using System.Collections.Generic;

public interface IBuildingModule : IExecutableEntity
{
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
