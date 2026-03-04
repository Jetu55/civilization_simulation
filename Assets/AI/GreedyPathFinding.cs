using System.Collections.Generic;
using UnityEngine;
using System;

public class GreedyPathFinding : IPathFinding
{
    GridSystem gridSystem;

    public GreedyPathFinding(GridSystem gridSystem)
    {
        if (gridSystem == null) throw new ArgumentNullException(nameof(gridSystem));
        this.gridSystem = gridSystem;
    }

    public List<Vector2Int> GetPath(Vector2Int currentPos, Vector2Int targetPos, bool fullPath = true, int iterations = 10)
    {
        return fullPath ? GetFullPath(currentPos, targetPos) : GetPartialPath(currentPos, targetPos, iterations);
    }

    private List<Vector2Int> GetFullPath(Vector2Int currentPos, Vector2Int targetPos)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        Vector2Int current = currentPos;
        while (current != targetPos)
        {
            current = GetNextStep(current, targetPos);
            path.Add(current);
        }
        return path;
    }

    private List<Vector2Int> GetPartialPath(Vector2Int currentPos, Vector2Int targetPos, int iterations)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        Vector2Int current = currentPos;
        int i = 0;
        while (current != targetPos || i < iterations)
        {
            current = GetNextStep(current, targetPos);
            path.Add(current);
        }
        return path;
    }

    private Vector2Int GetNextStep(Vector2Int currentPos, Vector2Int targetPos)
    {
        int bestDistance = 0;
        Vector2Int bestPos = currentPos;
        Vector2Int pos = currentPos;

        //Left
        pos.x -= 1;
        if(pos.x > 0 && gridSystem.IsGridWalkable(pos))
        {
            RefreshBestPos(pos, targetPos, ref bestDistance, ref bestPos);
        }

        //Right
        pos.x += 2;
        if (pos.x < gridSystem.Width && gridSystem.IsGridWalkable(pos))
        {
            RefreshBestPos(pos, targetPos, ref bestDistance, ref bestPos);
        }

        //Top
        pos.x -= 1;
        pos.y += 1;
        if (pos.y < gridSystem.Height && gridSystem.IsGridWalkable(pos))
        {
            RefreshBestPos(pos, targetPos, ref bestDistance, ref bestPos);
        }

        //Bottom
        pos.y -= 2;
        if (pos.y > 0 && gridSystem.IsGridWalkable(pos))
        {
            RefreshBestPos(pos, targetPos, ref bestDistance, ref bestPos);
        }

        return bestPos;
    }

    private void RefreshBestPos(Vector2Int pos, Vector2Int targetPos, ref int bestDistance, ref Vector2Int bestPos)
    {
        int distance = Mathf.Abs(targetPos.x - pos.x) + Mathf.Abs(targetPos.y - pos.y);
        if (bestDistance > distance)
        {
            bestDistance = distance;
            bestPos = pos;
        }
    }
}
