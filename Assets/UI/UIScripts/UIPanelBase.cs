using System;
using UnityEngine;
using UnityEngine.UIElements;

public abstract class UIPanelBase : MonoBehaviour
{
    public VisualElement Root { get; }
    public bool IsVisible { get; private set; }

    protected UIPanelBase(VisualElement root)
    {
        Root = root ?? throw new ArgumentNullException(nameof(root));
        Root.pickingMode = PickingMode.Position;
    }

    public void Show()
    {
        Root.style.display = DisplayStyle.Flex;
        IsVisible = true;
        OnShow();
    }

    public void Hide()
    {
        Root.style.display = DisplayStyle.None;
        IsVisible = false;
        OnHide();
    }

    public virtual void Refresh() { }
    protected virtual void OnShow() { }
    protected virtual void OnHide() { }
}
