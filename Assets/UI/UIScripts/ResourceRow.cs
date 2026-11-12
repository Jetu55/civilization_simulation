using UnityEngine;
using UnityEngine.UIElements;

public class ResourceRow : VisualElement
{
    readonly StatCard stored;
    readonly StatCard maximum;
    readonly StatCard pendingResources;
    readonly StatCard reserved;
    readonly StatCard production;
    readonly StatCard pendingProduction;
    readonly StatCard consumption;
    readonly StatCard pendingConsumption;
    readonly VisualElement resourceBarFg;

    public ResourceRow(string resourceGroup)
    {
        AddToClassList("resource-row");

        VisualElement topArea = new VisualElement();
        topArea.AddToClassList("resource-row-top-area");
        Add(topArea);

        Label resourceTitle = new Label(resourceGroup);
        resourceTitle.AddToClassList("h3");
        topArea.Add(resourceTitle);

        VisualElement resourceBarBg = new VisualElement();
        resourceBarBg.AddToClassList("resource-row-bar-background");
        topArea.Add(resourceBarBg);

        resourceBarFg = new VisualElement();
        resourceBarFg.AddToClassList("resource-row-bar-foreground");
        resourceBarBg.Add(resourceBarFg);

        GridContainer gridContainer = new GridContainer(4);
        Add(gridContainer);

        stored = new StatCard("Stored");
        gridContainer.Add(stored);

        maximum = new StatCard("Maximum");
        gridContainer.Add(maximum);

        pendingResources = new StatCard("Pending");
        gridContainer.Add(pendingResources);

        reserved = new StatCard("Reserved");
        gridContainer.Add(reserved);

        production = new StatCard("Production");
        gridContainer.Add(production);

        pendingProduction = new StatCard("Pending Production");
        gridContainer.Add(pendingProduction);

        consumption = new StatCard("Consumption");
        gridContainer.Add(consumption);

        pendingConsumption = new StatCard("Pending Consumption");
        gridContainer.Add(pendingConsumption);
    }

    public void Refresh(ResourceManager rm, ResourceGroup rg)
    {
        if(!rm.GlobalResources.TryGetValue(rg, out var stats)) return;

        float max = stats.MaxStorage;
        float inStore = stats.Stored;

        float barFgRatio = inStore / max;
        Color fgColor = barFgRatio <= 1 ? Color.Lerp(Color.red, Color.green, barFgRatio) : Color.blue;
        resourceBarFg.style.width = Length.Percent(Mathf.Clamp01(barFgRatio) * 100);
        resourceBarFg.style.backgroundColor = fgColor;

        stored.Value = $"{inStore:F0}";
        maximum.Value = $"{max:F0}";
        pendingResources.Value = $"{stats.PendingResources:F0}";
        reserved.Value = $"{stats.Reserved:F0}";

        production.Value = $"{stats.Production:F0}";
        pendingProduction.Value = $"{stats.ProductionPending:F0}";
        consumption.Value = $"{stats.Consumption:F0}";
        pendingConsumption.Value = $"{stats.ConsumptionPending:F0}";
    }
}
