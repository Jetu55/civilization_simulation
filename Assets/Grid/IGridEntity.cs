using UnityEngine;

public interface IGridEntity
{
    public bool IsWalkable { get; }
    public int Width { get; }
    public int Height { get; }
    public Vector2Int Position { get; } //bottom left coordinate
    public string ToString();
}