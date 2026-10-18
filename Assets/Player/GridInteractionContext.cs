using UnityEngine;

public readonly struct GridInteractionContext
{
    public readonly Vector2Int GridPosition;
    public readonly Vector3 WorldPosition;
    public readonly GridNodeData NodeData;
    public readonly GridSystem GridSystem;

    public GridInteractionContext(Vector2Int gridPos, Vector3 worldPos, GridNodeData nodeData, GridSystem gridSystem)
    {
        GridPosition = gridPos;
        WorldPosition = worldPos;
        NodeData = nodeData;
        GridSystem = gridSystem;
    }
}