using System;
using UnityEngine;
using static CitizenSpawner;

public class PlaceCitizenTool : IPlayerTool
{
    public string ToolName => $"Citizen Placement Tool: {(currentRace == null ? "null" : currentRace.RaceName)}";
    CitizenRaceSO currentRace;
    readonly ICivilizationIdentifier civilizationIdentifier;

    public PlaceCitizenTool(ICivilizationIdentifier civilizationIdentifier)
    {
        this.civilizationIdentifier = civilizationIdentifier ?? throw new ArgumentNullException(nameof(civilizationIdentifier));
    }

    public void OnEnter() { }

    public void OnExit()
    {
    }

    public void OnHover(in GridInteractionContext context)
    {
        
    }

    public void OnUse(in GridInteractionContext context)
    {
        byte id = context.NodeData.OwnerID;

        if (id <= 0) return;
        if (currentRace == null || !CanPlace(context)) return;

        Civilization civ = civilizationIdentifier.GetCivilization(id);

        Vector3 pos = new Vector3(context.GridPosition.x + 0.5f, 0, context.GridPosition.y + 0.5f);

        SpawnCitizen(civ, pos);
    }

    public void OnCancel()
    {
    }

    bool CanPlace(in GridInteractionContext context)
    {
        if(currentRace == null) return false;

        Civilization civ = civilizationIdentifier.GetCivilization(context.NodeData.OwnerID);

        return currentRace == civ.Data.RaceSO;
    }

    public void SetUpTool(CitizenRaceSO race) => currentRace = race;
}
