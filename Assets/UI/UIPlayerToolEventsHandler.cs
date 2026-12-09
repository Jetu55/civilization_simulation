using System;

public class UIPlayerToolEventsHandler : IDisposable
{
    readonly UIEvents uiEvents;
    readonly PlayerToolManager playerToolManager;
    readonly PlayerGridInteraction playerGridInteraction;

    public UIPlayerToolEventsHandler(UIEvents uiEvents, PlayerToolManager playerToolManager, PlayerGridInteraction playerGridInteraction)
    {
        this.uiEvents = uiEvents ?? throw new ArgumentNullException(nameof(uiEvents));
        this.playerToolManager = playerToolManager ?? throw new ArgumentNullException(nameof(playerToolManager));
        this.playerGridInteraction = playerGridInteraction ?? throw new ArgumentNullException(nameof(playerGridInteraction));

        uiEvents.ButtonActions.ResourcePlacementSelected += OnResourcePlacementSelected;
        uiEvents.ButtonActions.ToolResetButtonPressed += OnToolResetButtonPressed;
        uiEvents.ButtonActions.CitizenPlacementSelected += OnCitizenPlacementSelected;
        uiEvents.ButtonActions.CivilizationPlacementSelected += OnCivilizationPlacementSelected;
    }

    public void Dispose()
    {
        uiEvents.ButtonActions.ResourcePlacementSelected -= OnResourcePlacementSelected;
        uiEvents.ButtonActions.ToolResetButtonPressed -= OnToolResetButtonPressed;
        uiEvents.ButtonActions.CitizenPlacementSelected -= OnCitizenPlacementSelected;
        uiEvents.ButtonActions.CivilizationPlacementSelected -= OnCivilizationPlacementSelected;
    }

    void OnToolResetButtonPressed() => playerGridInteraction.SetTool(playerToolManager.DefaultTool);

    void OnResourcePlacementSelected(ResourceDataSO resource) => playerGridInteraction.SetTool(playerToolManager.GetPlaceResourceTool(resource));

    void OnCitizenPlacementSelected(CitizenRaceSO race) => playerGridInteraction.SetTool(playerToolManager.GetPlaceCitizenTool(race));

    void OnCivilizationPlacementSelected(CitizenRaceSO race) => playerGridInteraction.SetTool(playerToolManager.GetPlaceCivilizationTool(race));
}
