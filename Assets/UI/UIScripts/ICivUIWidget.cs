using UnityEngine.UIElements;

public interface IUIWidget
{
    VisualElement ViewRoot { get; }
    void Refresh();
    void Unbind();
}

public interface ICivUIWidget : IUIWidget
{
    void Bind(Civilization civ);
}

public interface IGridEntityUIWidget : IUIWidget
{
    void Bind(IGridEntity entity);
}

public interface IBuildingModuleUIWidget : IUIWidget
{
    void Bind(IBuildingModule module);
}