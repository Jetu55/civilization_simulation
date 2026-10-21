using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class RightInspectPanel : UIPanelBase
{
    readonly Label headerTitle;
    readonly VisualElement entityInspectContainer;
    readonly VisualElement civInspectContainer;
    readonly Button openDetailedViewBtn;

    readonly List<ICivUIWidget> summaryWidgets = new List<ICivUIWidget>();

    Civilization boundCiv;
    public event Action<Civilization> OnRequestDetailedView;

    public RightInspectPanel(VisualElement root) : base(root)
    {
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

        //entityStatPool = new UIElementPool<Label>(entityContainer, () => new Label());

        openDetailedViewBtn = new Button(() =>
        {
            if (boundCiv != null) OnRequestDetailedView?.Invoke(boundCiv);
        })
        {
            text = "Open Detailed View"
        };

        Hide();
    }

    public void AddCivSummaryWidget(ICivUIWidget widget)
    {
        summaryWidgets.Add(widget);

        civInspectContainer.Add(widget.ViewRoot);
        civInspectContainer.Add(openDetailedViewBtn);
    }

    public void ShowCivilization(Civilization civ)
    {
        if (civ == null) return;

        UnbindAll();
        boundCiv = civ;

        //entityInspectContainer.style.display = DisplayStyle.None;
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
            foreach (ICivUIWidget widget in summaryWidgets)
            {
                widget.Refresh();
            }
        }
        //else if (boundEntity != null)
        //{
        //    if (!boundEntity.IsValid)
        //    {
        //        Hide(); // Ha közben kivágták a fát vagy lerombolták az épületet, bezárjuk!
        //        return;
        //    }
        //    RefreshEntityStats();
        //}
    }

    protected override void OnHide() => UnbindAll();

    void UnbindAll()
    {
        //boundEntity = null;
        if (boundCiv != null)
        {
            foreach (var widget in summaryWidgets) widget.Unbind();
            boundCiv = null;
        }
    }
}
