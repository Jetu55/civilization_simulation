using System.Collections.Generic;
using UnityEngine;

public interface IGridFootprint
{
    public bool IsWalkable { get; }
    public int Width { get; }
    public int Height { get; }
    public Vector2Int Position { get; } //bottom left coordinate
}

public interface IGridEntity : IExecutableEntity, IUIDisplay, IUIDisplayCollection, IGridFootprint
{
    public Vector3 InteractPosition { get; }
    public bool IsValid { get; }
    public string Stringify();
    public void PlaceEntityToGridSystem(int x, int z, GridSystem gridSystem);
    public void RemoveEntityFromGridSystem(int x, int z, GridSystem gridSystem);
}

public interface ITerritory : IGridFootprint
{
    public int TerritoryRadius { get; }
    public bool IsTerritoryExpander { get; }
    public byte OwnerID { get; }
}

public interface ILockGrid : IGridFootprint
{
    public int LockRadius { get; } //the radius around the entity that should be locked from building on it
}

public interface IExecutableEntity
{
    public void Execute(CitizenEntity citizen);
}

public interface IUIDisplayCollection
{
    string CollectionDisplayName { get; }
    List<IUIDisplay> GetUICollection();
}

public interface IUIDisplay
{
    string DisplayName { get; }
    Dictionary<string, string> GetUIStats();
}