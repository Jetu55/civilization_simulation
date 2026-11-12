using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ResourceSummaryWidget : CivSummaryWidgetTemplate
{
    readonly Dictionary<ResourceGroup, StatLabel> resourceLabels = new Dictionary<ResourceGroup, StatLabel>();
    protected override string MainTitle => "Resources";

    ResourceManager currentResourceManager;

    public ResourceSummaryWidget() : base()
    {
        foreach(ResourceGroup group in Enum.GetValues(typeof(ResourceGroup)))
        {
            StatLabel resourceLabel = new StatLabel(group.ToString());
            resourceLabel.ChangeFlexDirection(FlexDirection.Column);

            resourceLabels[group] = resourceLabel;

            ViewRoot.Add(resourceLabel);
        }
    }

    public override void Bind(Civilization civ)
    {
        base.Bind(civ);
        currentResourceManager = civ.ResourceManager;
    }

    public override void Refresh()
    {
        if (currentResourceManager == null) return;

        foreach(var kvp in currentResourceManager.GlobalResources)
        {
            ResourceGroup group = kvp.Key;

            float stored = kvp.Value.Stored;
            float maxStorage = kvp.Value.MaxStorage;

            string capacityColorHex = ColorUtility.ToHtmlStringRGB(Color.Lerp(Color.red, Color.green, stored / maxStorage));
            string productionColorHex = "xxxxxx";

            float production = kvp.Value.Production;
            float consumption = kvp.Value.Consumption;

            if (production > consumption) productionColorHex = ColorUtility.ToHtmlStringRGB(Color.green);
            else if (production < consumption) productionColorHex = ColorUtility.ToHtmlStringRGB(Color.red);

            if(production == consumption)
            {
                resourceLabels[group].ValueText = $"Stored: <color=#{capacityColorHex}>{stored:F0}</color> / Max: {maxStorage:F0}\nProduction: {production:F1} --- Consumption: {consumption:F1}";
            }
            else
            {
                resourceLabels[group].ValueText = $"Stored: <color=#{capacityColorHex}>{stored:F0}</color> / Max: {maxStorage:F0}\nProduction: <color=#{productionColorHex}>{production:F1}</color> --- Consumption: <color=#{productionColorHex}>{consumption:F1}</color>";
            }
            
        }
    }

    public override void Unbind()
    {
        currentResourceManager = null;
    }
}
