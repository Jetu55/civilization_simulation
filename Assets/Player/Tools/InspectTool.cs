using UnityEngine;

public class InspectTool : IPlayerTool
{
    public string ToolName => "InspectTool";
    readonly UIEvents uiEvents;
    readonly ICivilizationIdentifier civilizationIdentifier;
    readonly Transform highlight;

    public InspectTool(UIEvents uiEvents, ICivilizationIdentifier civilizationIdentifier, Transform highlight)
    {
        this.uiEvents = uiEvents;
        this.civilizationIdentifier = civilizationIdentifier;
        this.highlight = highlight;
    }

    public void OnEnter() => highlight.gameObject.SetActive(true);
    public void OnExit() => highlight.gameObject.SetActive(false);

    public void OnHover(in GridInteractionContext context)
    {
        highlight.position = new Vector3(context.GridPosition.x, 0.05f, context.GridPosition.y);
    }

    public void OnUse(in GridInteractionContext context)
    {
        if (context.GridSystem.TryGetEntity(context.GridPosition.x, context.GridPosition.y, out IGridEntity entity))
        {
            uiEvents.InspectTool.InvokeEntitySelected(entity);
            return;
        }

        if (context.NodeData.OwnerID != 0)
        {
            Civilization civ = civilizationIdentifier.GetCivilization(context.NodeData.OwnerID);
            if (civ != null)
            {
                uiEvents.InspectTool.InvokeCivilizationSelected(civ);
            }
        }
    }

    public void OnCancel() => uiEvents.InspectTool.InvokeToolCancelled();
}