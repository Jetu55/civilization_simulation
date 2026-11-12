using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ResourceDetailedWidget : ICivUIWidget
{
    public VisualElement ViewRoot { get; }

    ResourceManager currentResourceManager;

    readonly Dictionary<ResourceGroup, ResourceRow> resourceLabels = new Dictionary<ResourceGroup, ResourceRow>();

    public ResourceDetailedWidget()
    {
        ViewRoot = new ScrollView();

        foreach (ResourceGroup group in Enum.GetValues(typeof(ResourceGroup)))
        {
            ResourceRow row = new ResourceRow(group.ToString());

            resourceLabels[group] = row;

            ViewRoot.Add(row);
        }
    }

    public void Bind(Civilization civ)
    {
        currentResourceManager = civ.ResourceManager;
        Refresh();
    }

    public void Refresh()
    {
        foreach(var kvp in resourceLabels)
        {
            kvp.Value.Refresh(currentResourceManager, kvp.Key);
        }
    }

    public void Unbind()
    {
        currentResourceManager = null;
    }
}
