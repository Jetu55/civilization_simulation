using UnityEngine.UIElements;

public interface ICivUIWidget
{
    VisualElement ViewRoot { get; }
    void Bind(Civilization civ);
    void Refresh();
    void Unbind();
}