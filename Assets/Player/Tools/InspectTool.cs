using UnityEngine;

public class InspectTool : IPlayerTool
{
    readonly SelectionUIController selectionUI;
    readonly ICivilizationIdentifier civilizationIdentifier;
    readonly Transform highlight;

    public InspectTool(SelectionUIController selectionUI, ICivilizationIdentifier civilizationIdentifier, Transform highlight)
    {
        this.selectionUI = selectionUI;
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
            selectionUI.ShowEntity(entity);
            return;
        }

        if (context.NodeData.OwnerID != 0)
        {
            Civilization civ = civilizationIdentifier.GetCivilization(context.NodeData.OwnerID);
            if (civ != null)
            {
                selectionUI.ShowCivilizationSummary(civ);
            }
        }
    }

    public void OnCancel() => selectionUI.HidePanel();
}