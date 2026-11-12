using UnityEngine;
using UnityEngine.UIElements;

public abstract class CivSummaryWidgetTemplate : ICivUIWidget
{
    public VisualElement ViewRoot { get; }
    protected abstract string MainTitle { get; }
    readonly protected Label mainTitle;

    public CivSummaryWidgetTemplate()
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

public abstract class GridEntityWidgetBase<T> : IGridEntityUIWidget where T : class, IGridEntity
{
    public VisualElement ViewRoot { get; }
    protected T BoundEntity { get; private set; }

    protected GridEntityWidgetBase(string title)
    {
        ViewRoot = new VisualElement();
        ViewRoot.AddToClassList("summary-widget");

        Label mainTitle = new Label(title);
        mainTitle.AddToClassList("summary-widget-title");
        ViewRoot.Add(mainTitle);
    }

    public void Bind(IGridEntity entity)
    {
        BoundEntity = entity as T;
        OnBind(BoundEntity);
        Refresh();
    }

    public void Unbind()
    {
        OnUnbind();
        BoundEntity = null;
    }

    protected virtual void OnBind(T entity) { }
    protected virtual void OnUnbind() { }
    public abstract void Refresh();
}