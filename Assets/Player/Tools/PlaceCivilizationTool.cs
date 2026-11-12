using System;
using UnityEngine;

public class PlaceCivilizationTool : IPlayerTool
{
    public string ToolName => $"Civilization Placement Tool: {(currentRace == null ? "null" : currentRace.RaceName)}";
    CitizenRaceSO currentRace;
    readonly UIEvents uiEvents;
    readonly CivilizationManager civManager;

    public PlaceCivilizationTool(UIEvents uiEvents, CivilizationManager civManager)
    {
        this.uiEvents = uiEvents ?? throw new ArgumentNullException(nameof(uiEvents));
        this.civManager = civManager != null ? civManager : throw new ArgumentNullException(nameof(civManager));
    }

    public void OnCancel()
    {
    }

    public void OnEnter()
    {
    }

    public void OnExit()
    {
    }

    public void OnHover(in GridInteractionContext context)
    {
    }

    public void OnUse(in GridInteractionContext context)
    {
        if (currentRace == null) return;

        if(civManager.TryPlaceCivilization(context.GridPosition, currentRace, out Civilization civ))
        {
            uiEvents.InspectTool.InvokeCivilizationSelected(civ);
        }
    }

    public void SetUpTool(CitizenRaceSO race) => currentRace = race;
}
