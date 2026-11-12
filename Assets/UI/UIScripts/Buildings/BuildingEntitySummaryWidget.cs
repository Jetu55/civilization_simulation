using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

public class BuildingEntitySummaryWidget : GridEntityWidgetBase<BuildingEntity>
{
    readonly Label modulesHeader;

    readonly StatCard nameCard;
    readonly StatCard hpCard;
    readonly StatCard posCard;
    readonly VisualElement modulesContainer;

    readonly Dictionary<Type, IBuildingModuleUIWidget> moduleWidgets = new();
    readonly List<IBuildingModuleUIWidget> activeModuleWidgets = new();

    public BuildingEntitySummaryWidget() : base("Building Details")
    {
        GridContainer baseStatsGrid = new GridContainer(2);
        ViewRoot.Add(baseStatsGrid);

        nameCard = new StatCard("Name");
        hpCard = new StatCard("Health");
        posCard = new StatCard("Coordinates");

        baseStatsGrid.Add(nameCard);
        baseStatsGrid.Add(hpCard);
        baseStatsGrid.Add(posCard);

        modulesHeader = new Label("Installed Modules");
        modulesHeader.AddToClassList("summary-widget-title");
        ViewRoot.Add(modulesHeader);

        modulesContainer = new VisualElement();
        ViewRoot.Add(modulesContainer);

        RegisterModuleWidget<IStorageModule>(new StorageModuleWidget());
        RegisterModuleWidget<IResourceGeneratorModule>(new ResourceGeneratorModuleWidget());
        RegisterModuleWidget<IResidentialBuildngModule>(new ResidentialModuleWidget());
    }

    public void RegisterModuleWidget<TModuleInterface>(IBuildingModuleUIWidget widget)
    {
        moduleWidgets[typeof(TModuleInterface)] = widget;
        widget.ViewRoot.style.display = DisplayStyle.None;
        modulesContainer.Add(widget.ViewRoot);
    }

    protected override void OnBind(BuildingEntity entity)
    {
        if (entity == null) return;

        nameCard.Value = entity.BuildingData.BuildingName;
        posCard.Value = entity.Position.ToString();

        int displayedModulesCount = 0;
        foreach (IBuildingModule module in entity.Modules)
        {
            foreach (var (interfaceType, widget) in moduleWidgets)
            {
                if (interfaceType.IsAssignableFrom(module.GetType()))
                {
                    widget.ViewRoot.style.display = DisplayStyle.Flex;
                    widget.Bind(module);
                    activeModuleWidgets.Add(widget);
                    displayedModulesCount++;
                    break;
                }
            }
        }

        if (displayedModulesCount <= 0) modulesHeader.style.display = DisplayStyle.None;
        else modulesHeader.style.display = DisplayStyle.Flex;
    }

    public override void Refresh()
    {
        if (BoundEntity == null) return;

        IHealth health = BoundEntity.GetHealth();
        hpCard.Value = $"{health.HP:F0} / {health.MaxHP:F0}";

        foreach (IBuildingModuleUIWidget activeWidget in activeModuleWidgets)
        {
            activeWidget.Refresh();
        }
    }

    protected override void OnUnbind()
    {
        foreach (IBuildingModuleUIWidget activeWidget in activeModuleWidgets)
        {
            activeWidget.Unbind();
            activeWidget.ViewRoot.style.display = DisplayStyle.None;
        }
        activeModuleWidgets.Clear();
    }
}