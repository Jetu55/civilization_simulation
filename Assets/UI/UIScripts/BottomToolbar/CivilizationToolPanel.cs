using System.Collections.Generic;
using UnityEngine.UIElements;

public class CivilizationToolPanel : ContentPanelBase
{
    CitizenRaceSO selectedRace;
    CitizenRaceSO SelectedRace
    {
        get => selectedRace;
        set 
        {
            SetEnabledForPlaceButtons(value != null);
            selectedRace = value;
        }
    }

    readonly Button placeCitizen;
    readonly Button placeCivilization;

    public CivilizationToolPanel(UIEvents uiEvents, List<CitizenRaceSO> races)
    {
        AddToClassList("race-panel");

        VisualElement raceContainer = new VisualElement();
        raceContainer.AddToClassList("race-container");
        Add(raceContainer);

        int gridCount = (races.Count + 1) / 2 + 1;
        GridContainer raceGrid = new GridContainer(gridCount);
        raceContainer.Add(raceGrid);

        placeCitizen = new Button(() =>
        {
            if (SelectedRace == null) return;
            uiEvents.ButtonActions.InvokeCitizenPlacementSelected(SelectedRace);
        })
        {
            text = "Place Citizen"
        };
        raceGrid.Add(placeCitizen, gridCount - 1);

        placeCivilization = new Button(() =>
        {
            if (SelectedRace == null) return;
            uiEvents.ButtonActions.InvokeCivilizationPlacementSelected(SelectedRace);
        })
        {
            text = "Place Civilization"
        };
        raceGrid.Add(placeCivilization, gridCount - 1);

        int count = 0;
        foreach(CitizenRaceSO race in races)
        {
            IconButton button = new IconButton(race.Icon, race.RaceName, () =>
            {
                SelectedRace = race;
            });
            raceGrid.Add(button, count % (gridCount - 1));
            count++;
        }
    }

    void SetEnabledForPlaceButtons(bool isEnabled)
    {
        if(isEnabled)
        {
            placeCitizen.style.display = DisplayStyle.Flex;
            placeCivilization.style.display = DisplayStyle.Flex;
        }
        else
        {
            placeCitizen.style.display = DisplayStyle.None;
            placeCivilization.style.display = DisplayStyle.None;
        }
    }

    protected override void OnHide()
    {
        SelectedRace = null;
        SetEnabledForPlaceButtons(false);
    }

    protected override void OnShow()
    {
        SelectedRace = null;
        SetEnabledForPlaceButtons(false);
    }
}
