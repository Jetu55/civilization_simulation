using System;
using System.Collections.Generic;
using UnityEngine;

public class GreedyPathFinding : IPathFinding
{
    GridSystem gridSystem;

    public GreedyPathFinding(GridSystem gridSystem)
    {
        if (gridSystem == null) throw new ArgumentNullException(nameof(gridSystem));
        this.gridSystem = gridSystem;
    }

    public void FillPath(List<Vector3> pathList, Action pathChanged, Vector3 currentPos, Vector3 targetPos, int iterations)
    {
        pathList.Clear();
        Vector3Int currPos = new Vector3Int(Mathf.FloorToInt(currentPos.x), 0, Mathf.FloorToInt(currentPos.z));
        Vector3Int targPos = new Vector3Int(Mathf.FloorToInt(targetPos.x), 0, Mathf.FloorToInt(targetPos.z));
        GetPartialPath(pathList, currPos, targPos, iterations);
        pathChanged();
    }

    //private void GetFullPath(List<Vector3> pathList, Vector3Int currentPos, Vector3Int targetPos)
    //{
    //    Vector3Int current = currentPos;
    //    while (current != targetPos)
    //    {
    //        current = GetNextStep(current, targetPos);
    //        pathList.Add(current);
    //    }
    //}

    private void GetPartialPath(List<Vector3> pathList, Vector3Int currentPos, Vector3Int targetPos, int iterations)
    {
        Vector3Int current = currentPos;
        Vector3Int previous = new Vector3Int(-1, -1, -1);
        int i = 0;

        while ((current != targetPos) && i < iterations)
        {
            if (pathList.Count > 1)
            {
                Vector3 prev = pathList[pathList.Count - 2];
                previous.x = (int)prev.x;
                previous.y = (int)prev.y;
                previous.z = (int)prev.z;
            }
            current = GetNextStep(current, targetPos, previous);
            pathList.Add(current);
            i++;
        }
    }

    private static readonly Vector3Int[] directions = new Vector3Int[]
    {
        new Vector3Int(-1, 0, 0),
        new Vector3Int(1, 0, 0),
        new Vector3Int(0, 0, 1),
        new Vector3Int(0, 0, -1)
    };

    private Vector3Int GetNextStep(Vector3Int currentPos, Vector3Int targetPos, Vector3Int previous)
    {
        int bestDistance = int.MaxValue;
        Vector3Int bestPos = currentPos;

        foreach (Vector3Int dir in directions)
        {
            Vector3Int next = currentPos + dir;

            if (next.x < 0 || next.x >= gridSystem.Width || next.z < 0 || next.z >= gridSystem.Height) continue;

            if (!gridSystem.IsGridWalkable(next.x, next.z)) continue;

            if (next == previous) continue;

            int distance = (targetPos.x - next.x) * (targetPos.x - next.x) + (targetPos.z - next.z) * (targetPos.z - next.z);
            if (bestDistance > distance)
            {
                bestDistance = distance;
                bestPos = next;
            }
        }

        return bestPos;
    }

    private void RefreshBestPos(Vector3Int pos, Vector3Int targetPos, ref int bestDistance, ref int bestX, ref int bestZ)
    {
        int distance = Math.Abs(targetPos.x - pos.x) + Math.Abs(targetPos.z - pos.z);
        if (bestDistance > distance)
        {
            bestDistance = distance;
            bestX = pos.x;
            bestZ = pos.z;
        }
    }

    private void RefreshBestPos2(Vector3Int pos, Vector3Int targetPos, ref int bestDistance, ref Vector3Int bestPos)
    {
        int distance = (targetPos.x - pos.x) * (targetPos.x - pos.x) + (targetPos.z - pos.z) * (targetPos.z - pos.z);
        if (bestDistance > distance)
        {
            bestDistance = distance;
            bestPos = pos;
        }
    }
}
