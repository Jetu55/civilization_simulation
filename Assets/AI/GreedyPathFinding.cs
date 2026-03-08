using System.Collections.Generic;
using UnityEngine;
using System;
using Unity.VisualScripting;

public class GreedyPathFinding : IPathFinding
{
    GridSystem gridSystem;

    public GreedyPathFinding(GridSystem gridSystem)
    {
        if (gridSystem == null) throw new ArgumentNullException(nameof(gridSystem));
        this.gridSystem = gridSystem;
    }

    public void FillPath(List<Vector3> pathList, Vector3 currentPos, Vector3 targetPos, int iterations)
    {
        pathList.Clear();
        Vector3Int currPos = new Vector3Int(Mathf.FloorToInt(currentPos.x), 0, Mathf.FloorToInt(currentPos.z));
        Vector3Int targPos = new Vector3Int(Mathf.FloorToInt(targetPos.x), 0, Mathf.FloorToInt(targetPos.z));
        GetPartialPath(pathList, currPos, targPos, iterations);
    }

    private void GetFullPath(List<Vector3> pathList, Vector3Int currentPos, Vector3Int targetPos)
    {
        Vector3Int current = currentPos;
        while (current != targetPos)
        {
            current = GetNextStep(current, targetPos);
            pathList.Add(current);
        }
    }

    private void GetPartialPath(List<Vector3> pathList, Vector3Int currentPos, Vector3Int targetPos, int iterations)
    {
        Vector3Int current = currentPos;
        int i = 0;

        while ((current != targetPos) && i < iterations)
        {
            current = GetNextStep(current, targetPos);
            pathList.Add(current);
            i++;
        }
    }

    private Vector3Int GetNextStep(Vector3Int currentPos, Vector3Int targetPos)
    {
        int bestDistance = int.MaxValue;
        int bestX = currentPos.x;
        int bestZ = currentPos.z;

        int x = bestX;
        int z = bestZ;

        //Left
        x -= 1;
        if (x >= 0 && gridSystem.IsGridWalkable(x, z))
        {
            int distance = Math.Abs(targetPos.x - x) + Math.Abs(targetPos.z - z);
            if (bestDistance > distance)
            {
                bestDistance = distance;
                bestX = x;
                bestZ = z;
            }
        }

        //Right
        x += 2;
        if (x < gridSystem.Width && gridSystem.IsGridWalkable(x, z))
        {
            int distance = Math.Abs(targetPos.x - x) + Math.Abs(targetPos.z - z);
            if (bestDistance > distance)
            {
                bestDistance = distance;
                bestX = x;
                bestZ = z;
            }
        }

        //Top
        x -= 1;
        z += 1;
        if (z < gridSystem.Height && gridSystem.IsGridWalkable(x, z))
        {
            int distance = Math.Abs(targetPos.x - x) + Math.Abs(targetPos.z - z);
            if (bestDistance > distance)
            {
                bestDistance = distance;
                bestX = x;
                bestZ = z;
            }
        }

        //Bottom
        z -= 2;
        if (z > 0 && gridSystem.IsGridWalkable(x, z))
        {
            int distance = Math.Abs(targetPos.x - x) + Math.Abs(targetPos.z - z);
            if (bestDistance > distance)
            {
                bestDistance = distance;
                bestX = x;
                bestZ = z;
            }
        }

        return new Vector3Int(bestX, 0, bestZ);
    }

    private void RefreshBestPos(Vector3Int pos, Vector3Int targetPos, ref int bestDistance, ref Vector3Int bestPos)
    {
        int distance = Math.Abs(targetPos.x - pos.x) + Math.Abs(targetPos.z - pos.z);
        if (bestDistance > distance)
        {
            bestDistance = distance;
            bestPos = pos;
        }
    }
}
