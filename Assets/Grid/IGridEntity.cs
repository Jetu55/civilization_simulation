using UnityEngine;

public interface IGridEntity : IExecutable
{
    public bool IsWalkable { get; }
    public int Width { get; }
    public int Height { get; }
    public int LockRadius { get; } //the radius around the entity that should be locked from building on it
    public Vector2Int Position { get; } //bottom left coordinate

    public bool IsValid { get; }
    public string ToString();
}

public interface ITerritory
{
    public int TerritoryRadius { get; }
    public byte OwnerID { get; }
}

public interface IExecutable
{
    public void Execute(CitizenEntity citizen);
}