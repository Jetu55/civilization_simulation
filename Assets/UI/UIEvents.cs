using System;

public class UIEvents
{
    public PlayerToolEvents PlayerTool { get; } = new PlayerToolEvents();
    public class PlayerToolEvents
    {
        public event Action<IPlayerTool> PlayerToolChanged;
        public void InvokePlayerToolChanged(IPlayerTool playerTool) => PlayerToolChanged?.Invoke(playerTool);
    }


    public InspectToolEvents InspectTool { get; } = new InspectToolEvents();
    public class InspectToolEvents
    {
        public event Action ToolCancelled;
        public void InvokeToolCancelled() => ToolCancelled?.Invoke();


        public event Action<IGridEntity> EntitySelected;
        public void InvokeEntitySelected(IGridEntity entity) => EntitySelected?.Invoke(entity);


        public event Action<Civilization> CivilizationSelected;
        public void InvokeCivilizationSelected(Civilization civ) => CivilizationSelected?.Invoke(civ);
    }


    public ButtonActionsEvents ButtonActions { get; } = new ButtonActionsEvents();
    public class ButtonActionsEvents
    {
        public event Action ToolResetButtonPressed;
        public void InvokeToolResetButtonPressed() => ToolResetButtonPressed?.Invoke();


        public event Action<ResourceDataSO> ResourcePlacementSelected;
        public void InvokeResourcePlacementSelected(ResourceDataSO resource) => ResourcePlacementSelected?.Invoke(resource);


        public event Action<CitizenRaceSO> CitizenPlacementSelected;
        public void InvokeCitizenPlacementSelected(CitizenRaceSO race) => CitizenPlacementSelected?.Invoke(race);


        public event Action<CitizenRaceSO> CivilizationPlacementSelected;
        public void InvokeCivilizationPlacementSelected(CitizenRaceSO race) => CivilizationPlacementSelected?.Invoke(race);
    }


    public TerritoryEvents Territory { get; } = new TerritoryEvents();
    public class TerritoryEvents
    {
        public event Action BorderTerritoryPressed;
        public void InvokeBorderTerritoryPressed() => BorderTerritoryPressed?.Invoke();


        public event Action FullTerritoryPressed;
        public void InvokeFullTerritoryPressed() => FullTerritoryPressed?.Invoke();
    }
}
