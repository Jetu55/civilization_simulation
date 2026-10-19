using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ResourceSummaryWidget : ICivUIWidget
{
    public VisualElement ViewRoot { get; }
    readonly Dictionary<ResourceGroup, Label> resourceLabels = new Dictionary<ResourceGroup, Label>();
    ResourceManager currentResourceManager;

    public ResourceSummaryWidget()
    {
        ViewRoot = new VisualElement();

        Label mainTitle = new Label("Resources");

        ViewRoot.Add(mainTitle);

        foreach(ResourceGroup group in Enum.GetValues(typeof(ResourceGroup)))
        {
            Label resourceLabel = new Label();
            resourceLabels[group] = resourceLabel;
            ViewRoot.Add(resourceLabel);
        }
    }

    public void Bind(Civilization civ)
    {
        currentResourceManager = civ.ResourceManager;
        Refresh();
    }

    public void Refresh()
    {
        if (currentResourceManager == null) return;

        foreach(var kvp in currentResourceManager.GlobalResources)
        {
            ResourceGroup group = kvp.Key;

            resourceLabels[group].text = $"Stored: {kvp.Value.Stored:F0} / Max: {kvp.Value.MaxStorage:F0} | Production: {kvp.Value.Production:F1} --- Consumption: {kvp.Value.Consumption:F1}";
        }
    }

    public void Unbind()
    {
        currentResourceManager = null;
    }
}
