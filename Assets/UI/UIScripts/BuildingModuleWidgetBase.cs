using UnityEngine.UIElements;

public abstract class BuildingModuleWidgetBase<T> : IBuildingModuleUIWidget where T : class, IBuildingModule
{
    public VisualElement ViewRoot { get; }
    protected T BoundModule { get; private set; }

    protected BuildingModuleWidgetBase(string moduleTitle)
    {
        ViewRoot = new ContentBox();
        Label title = new Label(moduleTitle);
        title.AddToClassList("h3");
        ViewRoot.Add(title);
    }

    public void Bind(IBuildingModule module)
    {
        BoundModule = module as T;
        OnBind(BoundModule);
        Refresh();
    }

    public void Unbind()
    {
        OnUnbind();
        BoundModule = null;
    }

    protected virtual void OnBind(T module) { }
    protected virtual void OnUnbind() { }
    public abstract void Refresh();
}