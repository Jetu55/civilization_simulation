using UnityEngine;
using UnityEngine.UIElements;

public abstract class ContentPanelBase : VisualElement
{
    public void Hide()
    {
        style.display = DisplayStyle.None;
        OnHide();
    }

    public void Show()
    {
        style.display = DisplayStyle.Flex;
        OnShow();
    }

    protected abstract void OnHide();
    protected abstract void OnShow();
}