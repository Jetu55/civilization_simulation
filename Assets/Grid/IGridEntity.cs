using UnityEngine;

public interface IGridEntity
{
    public bool IsWalkable { get; }
    public int Width { get; }
    public int Height { get; }
    public int LockRadius { get; } //the radius around the entity that should be locked from building on it
    public Vector2Int Position { get; } //bottom left coordinate
    public string ToString();

    public void Execute(CitizenEntity citizen);
}