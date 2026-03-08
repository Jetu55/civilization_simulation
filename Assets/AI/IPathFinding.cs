using System.Collections.Generic;
using UnityEngine;

public interface IPathFinding
{
    public void FillPath(List<Vector3> pathList, Vector3 currentPos, Vector3 targetPos, int iterations = 1000);
}
