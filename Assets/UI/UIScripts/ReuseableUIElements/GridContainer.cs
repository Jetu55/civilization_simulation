using System;
using UnityEngine.UIElements;

using FD = UnityEngine.UIElements.FlexDirection;

public class GridContainer : VisualElement
{
    protected readonly VisualElement[] containers;
    protected int totalItems;

    public GridContainer(int containerCount = 2)
    {
        if (containerCount <= 0) throw new ArgumentException($"[{name}] ContainerCount was <= 0");

        AddToClassList("grid");
        style.flexDirection = FD.Row;

        containers = new VisualElement[containerCount];

        for (int i = 0; i < containerCount; i++)
        {
            VisualElement container = new VisualElement();
            container.AddToClassList("grid-container");
            container.style.flexDirection = FD.Column;
            containers[i] = container;
            hierarchy.Add(container);
        }
    }

    public void Add(VisualElement child, int containerNumber)
    {
        if (containerNumber >= containers.Length) return;

        AddVisualElement(child, containerNumber);
    }

    public new void Add(VisualElement child)
    {
        int index = totalItems % containers.Length;

        AddVisualElement(child, index);
    }

    void AddVisualElement(VisualElement child, int index)
    {
        totalItems++;
        containers[index].Add(child);
    }
}
