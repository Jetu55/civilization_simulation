using System;
using UnityEngine;

public class PlayerGridInteraction
{
    GridSystem gridSystem;
    GridEvents gridEvents;
    readonly ILogger logger;
    readonly IPlayerTool defaultInspectTool;
    readonly UIEvents uiEvents;

    IPlayerTool currentTool;

    public PlayerGridInteraction(GridSystem gridSystem, GridEvents gridEvents, ILogger logger, IPlayerTool defaultInspectTool, UIEvents uiEvents)
    {
        this.gridSystem = gridSystem ?? throw new ArgumentNullException(nameof(gridSystem));
        this.gridEvents = gridEvents ?? throw new ArgumentNullException(nameof(gridEvents));
        this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        this.defaultInspectTool = defaultInspectTool ?? throw new ArgumentNullException(nameof(defaultInspectTool));
        this.uiEvents = uiEvents ?? throw new ArgumentNullException(nameof(uiEvents));

        SetTool(this.defaultInspectTool);
    }

    public void SetTool(IPlayerTool newTool)
    {
        currentTool ??= defaultInspectTool;

        if(currentTool != newTool)
        {
            currentTool?.OnExit();
            currentTool = newTool ?? defaultInspectTool;
            currentTool.OnEnter();
        }
        uiEvents.PlayerTool.InvokePlayerToolChanged(newTool);
    }

    public void ResetToDefaultTool() => SetTool(defaultInspectTool);

    public void HandleHover()
    {
        if (TryGetGridContext(out GridInteractionContext context))
        {
            currentTool?.OnHover(in context);
        }
    }

    public void HandleClick()
    {
        if (TryGetGridContext(out GridInteractionContext context))
        {
            logger.Log(gridSystem.ToString(context.GridPosition.x, context.GridPosition.y));
            currentTool?.OnUse(in context);
        }
    }

    public void HandleRightClick()
    {
        currentTool?.OnCancel();
        // Ha nem az alapértelmezett InspectTool-ban voltunk (hanem pl. fát raktunk le), 
        // jobb klikkre lépjen vissza Inspect módba!
        if (currentTool != defaultInspectTool)
        {
            ResetToDefaultTool();
        }
    }

    private bool TryGetGridContext(out GridInteractionContext context)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            int x = Mathf.FloorToInt(hit.point.x);
            int z = Mathf.FloorToInt(hit.point.z);

            if (x >= 0 && x < gridSystem.Width && z >= 0 && z < gridSystem.Height)
            {
                Vector2Int gridPos = new Vector2Int(x, z);
                GridNodeData nodeData = gridSystem.GetNode(x, z);
                context = new GridInteractionContext(gridPos, hit.point, nodeData, gridSystem, gridEvents);
                return true;
            }
        }

        context = default;
        return false;
    }
}