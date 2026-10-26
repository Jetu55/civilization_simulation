using UnityEngine;
using UnityEngine.UIElements;

public abstract class SummaryWidgetTemplate : ICivUIWidget
{
    public VisualElement ViewRoot { get; }
    protected abstract string MainTitle { get; }
    readonly protected Label mainTitle;

    public SummaryWidgetTemplate()
    {
        ViewRoot = new VisualElement();
        ViewRoot.AddToClassList("summary-widget");

        mainTitle = new Label(MainTitle);
        mainTitle.AddToClassList("summary-widget-title");
        ViewRoot.Add(mainTitle);
    }

    public virtual void Bind(Civilization civ)
    {
        mainTitle.style.color = civ.Data.CivColor;
        Refresh();
    }

    public abstract void Refresh();

    public abstract void Unbind();
}
