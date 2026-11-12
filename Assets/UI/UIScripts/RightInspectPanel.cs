using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class RightInspectPanel : UIPanelBase
{
    Label headerTitle;
    VisualElement entityInspectContainer;
    VisualElement civInspectContainer;
    Button openDetailedViewBtn;

    readonly List<ICivUIWidget> summaryWidgets = new();
    readonly Dictionary<Type, IGridEntityUIWidget> entityWidgets = new();

    Civilization boundCiv;
    IGridEntity boundEntity;
    IGridEntityUIWidget activeEntityWidget;

    readonly UIEvents uiEvents;

    public event Action<Civilization> OnRequestDetailedView;

    public RightInspectPanel(UIEvents uiEvents)
    {
        this.uiEvents = uiEvents;

        uiEvents.InspectTool.EntitySelected += ShowEntity;
        uiEvents.InspectTool.CivilizationSelected += ShowCivilization;
        uiEvents.InspectTool.ToolCancelled += Hide;
    }

    protected override void OnBuildUI()
    {
        Root.Clear();

        VisualElement header = new VisualElement { style = { flexDirection = FlexDirection.Row, justifyContent = Justify.SpaceBetween } };
        headerTitle = new Label("Inspector");
        Button closeBtn = new Button(Hide) { text = "X" };
        header.Add(headerTitle);
        header.Add(closeBtn);
        Root.Add(header);

        civInspectContainer = new VisualElement();
        Root.Add(civInspectContainer);

        entityInspectContainer = new VisualElement();
        Root.Add(entityInspectContainer);

        foreach (ICivUIWidget widget in summaryWidgets)
        {
            civInspectContainer.Add(widget.ViewRoot);
        }

        openDetailedViewBtn = new Button(() =>
        {
            if (boundCiv != null) OnRequestDetailedView?.Invoke(boundCiv);
        })
        {
            text = "Open Detailed View"
        };
        civInspectContainer.Add(openDetailedViewBtn);

        foreach (var widget in entityWidgets.Values)
        {
            widget.ViewRoot.style.display = DisplayStyle.None;
            entityInspectContainer.Add(widget.ViewRoot);
        }

        Hide();
    }

    public void RegisterEntityWidget<TEntity>(IGridEntityUIWidget widget) where TEntity : IGridEntity
    {
        entityWidgets[typeof(TEntity)] = widget;
        if (entityInspectContainer != null)
        {
            widget.ViewRoot.style.display = DisplayStyle.None;
            entityInspectContainer.Add(widget.ViewRoot);
        }
    }

    public void ShowEntity(IGridEntity entity)
    {
        if (entity == null || !entity.IsValid) return;

        UnbindAll();
        boundEntity = entity;

        civInspectContainer.style.display = DisplayStyle.None;
        entityInspectContainer.style.display = DisplayStyle.Flex;
        headerTitle.text = "Entity Inspector";

        if (entityWidgets.TryGetValue(entity.GetType(), out activeEntityWidget))
        {
            activeEntityWidget.ViewRoot.style.display = DisplayStyle.Flex;
            activeEntityWidget.Bind(entity);
        }

        Show();
    }

    public void AddCivSummaryWidget(ICivUIWidget widget)
    {
        summaryWidgets.Add(widget);
        if(civInspectContainer != null)
        {
            civInspectContainer.Add(widget.ViewRoot);
            civInspectContainer.Add(openDetailedViewBtn);
        }
    }

    public void ShowCivilization(Civilization civ)
    {
        if (civ == null) return;

        UnbindAll();
        boundCiv = civ;

        entityInspectContainer.style.display = DisplayStyle.None;
        civInspectContainer.style.display = DisplayStyle.Flex;
        headerTitle.text = $"{civ.Name} ({civ.Data.RaceSO.RaceName})";

        foreach (ICivUIWidget widget in summaryWidgets)
        {
            widget.Bind(civ);
        }

        Show();
    }

    public override void Refresh()
    {
        if (!IsVisible) return;

        if (boundCiv != null)
        {
            if (!boundCiv.IsValid) { Hide(); return; }
            foreach (ICivUIWidget widget in summaryWidgets) widget.Refresh();
        }
        else if (boundEntity != null)
        {
            if (!boundEntity.IsValid) { Hide(); return; }
            activeEntityWidget?.Refresh();
        }
    }

    protected override void OnHide()
    {
        UnbindAll();
    }

    void UnbindAll()
    {
        if (boundCiv != null)
        {
            foreach (var widget in summaryWidgets) widget.Unbind();
            boundCiv = null;
        }

        if (boundEntity != null)
        {
            if (activeEntityWidget != null)
            {
                activeEntityWidget.Unbind();
                activeEntityWidget.ViewRoot.style.display = DisplayStyle.None;
                activeEntityWidget = null;
            }
            boundEntity = null;
        }
    }
}
