using System;
using UnityEngine;

public class UITerritoryEventsHandler : IDisposable
{
    readonly UIEvents uiEvents;
    readonly BorderTerritoryVisualizer borderTerritoryVisualizer;
    readonly FullTerritoryVisualizer fullTerritoryVisualizer;

    public UITerritoryEventsHandler(UIEvents uiEvents, BorderTerritoryVisualizer borderTerritoryVisualizer, FullTerritoryVisualizer fullTerritoryVisualizer)
    {
        this.uiEvents = uiEvents ?? throw new ArgumentNullException(nameof(uiEvents));
        this.borderTerritoryVisualizer = borderTerritoryVisualizer != null ? borderTerritoryVisualizer : throw new ArgumentNullException(nameof(borderTerritoryVisualizer));
        this.fullTerritoryVisualizer = fullTerritoryVisualizer != null ? fullTerritoryVisualizer : throw new ArgumentNullException(nameof(fullTerritoryVisualizer));
    
        uiEvents.Territory.BorderTerritoryPressed += OnBorderTerritoryPressed;
        uiEvents.Territory.FullTerritoryPressed += OnFullTerritoryPressed;
    }

    public void Dispose()
    {
        uiEvents.Territory.BorderTerritoryPressed -= OnBorderTerritoryPressed;
        uiEvents.Territory.FullTerritoryPressed -= OnFullTerritoryPressed;
    }

    void OnBorderTerritoryPressed() => borderTerritoryVisualizer.SwitchVisibility();
    void OnFullTerritoryPressed() => fullTerritoryVisualizer.SwitchVisibility();
}
