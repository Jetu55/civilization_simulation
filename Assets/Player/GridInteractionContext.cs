using UnityEngine;

public readonly struct GridInteractionContext
{
    public readonly Vector2Int GridPosition;
    public readonly Vector3 WorldPosition;
    public readonly GridNodeData NodeData;
    public readonly GridSystem GridSystem;
    public readonly GridEvents GridEvents;

    public GridInteractionContext(Vector2Int gridPos, Vector3 worldPos, GridNodeData nodeData, GridSystem gridSystem, GridEvents gridEvents)
    {
        GridPosition = gridPos;
        WorldPosition = worldPos;
        NodeData = nodeData;
        GridSystem = gridSystem;
        GridEvents = gridEvents;
    }
}