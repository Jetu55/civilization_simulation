using System;
using UnityEngine;
using UnityEngine.UIElements;

public abstract class UIPanelBase
{
    public VisualElement Root { get; private set; }
    public bool IsVisible { get; private set; }

    public void BindRoot(VisualElement root)
    {
        Root = root ?? throw new ArgumentNullException(nameof(root));
        Root.pickingMode = PickingMode.Position;

        OnBuildUI();
    }

    public void Show()
    {
        if (Root == null) return;
        Root.style.display = DisplayStyle.Flex;
        IsVisible = true;
        OnShow();
    }

    public void Hide()
    {
        if (Root == null) return;
        Root.style.display = DisplayStyle.None;
        IsVisible = false;
        OnHide();
    }

    public virtual void Refresh() { }
    protected abstract void OnBuildUI();
    protected virtual void OnShow() { }
    protected virtual void OnHide() { }
}
