using System.Collections.Generic;
using UnityEngine;

public interface IPathFinding
{
    public List<Vector2Int> GetPath(Vector2Int currentPos, Vector2Int targetPos, bool fullPath, int iterations);
}
