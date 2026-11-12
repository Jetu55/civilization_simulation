using UnityEngine;
using System;

public class PlayerToolManager
{
    readonly InspectTool inspectTool;
    readonly PlaceResourceTool placeResourceTool;
    readonly PlaceCitizenTool placeCitizenTool;
    readonly PlaceCivilizationTool placeCivilizationTool;

    public IPlayerTool DefaultTool { get; private set; }

    public PlayerToolManager(UIEvents uiEvents, ICivilizationIdentifier civilizationIdentifier, Transform selectionHighlight, 
        BiomeResourceCatalog biomeResourceCatalog, CivilizationManager civilizationManager
        )
    {
        if (uiEvents == null) throw new ArgumentNullException(nameof(uiEvents));
        if (civilizationIdentifier == null) throw new ArgumentNullException(nameof(civilizationIdentifier));
        if (selectionHighlight == null) throw new ArgumentNullException(nameof(selectionHighlight));
        if (biomeResourceCatalog == null) throw new ArgumentNullException(nameof(biomeResourceCatalog));
        if (civilizationManager == null) throw new ArgumentNullException(nameof(civilizationManager));

        inspectTool = new InspectTool(uiEvents, civilizationIdentifier, selectionHighlight);
        placeResourceTool = new PlaceResourceTool(biomeResourceCatalog);
        placeCitizenTool = new PlaceCitizenTool(civilizationIdentifier);
        placeCivilizationTool = new PlaceCivilizationTool(uiEvents, civilizationManager);

        DefaultTool = inspectTool;
    }

    public InspectTool GetInspectTool() => inspectTool;
    public PlaceResourceTool GetPlaceResourceTool(ResourceDataSO resource)
    {
        placeResourceTool.SetUpTool(resource);
        return placeResourceTool;
    }

    public PlaceCitizenTool GetPlaceCitizenTool(CitizenRaceSO race)
    {
        placeCitizenTool.SetUpTool(race);
        return placeCitizenTool;
    }

    public PlaceCivilizationTool GetPlaceCivilizationTool(CitizenRaceSO race)
    {
        placeCivilizationTool.SetUpTool(race);
        return placeCivilizationTool;
    }
}
