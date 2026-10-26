using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UIElements;

public class GridTemplate : VisualElement
{
    List<VisualElement> containers = new List<VisualElement>();
    int totalItems;

    public GridTemplate(FlexDirection direction, int containerCount)
    {
        if (containerCount <= 0) throw new ArgumentException("[GridTemplate] ContainerCount was <= 0");

        AddToClassList("grid");
        style.flexDirection = direction;

        FlexDirection oppositeDir = Opposite(direction);

        for (int i = 0; i < containerCount; i++)
        {
            VisualElement container = new VisualElement();
            container.style.flexDirection = oppositeDir;
            containers.Add(container);
            base.Add(container);
            container.AddToClassList("grid-container");
            /*if (i != containerCount - 1)*/ container.AddToClassList("grid-container-not-last-instance");
        }
    }

    public void Add(VisualElement child, int containerNumber)
    {
        if (containerNumber >= containers.Count) return;

        AddVisualElement(child, containerNumber);
    }

    public new void Add(VisualElement child)
    {
        int index = totalItems % containers.Count;

        AddVisualElement(child, index);
    }

    void AddVisualElement(VisualElement child, int index)
    {
        totalItems++;
        containers[index].Add(child);
        child.AddToClassList("grid-element");
    }

    FlexDirection Opposite(FlexDirection direction)
    {
        return direction switch
        {
            FlexDirection.Column => FlexDirection.Row,
            FlexDirection.ColumnReverse => FlexDirection.RowReverse,
            FlexDirection.Row => FlexDirection.Column,
            FlexDirection.RowReverse => FlexDirection.ColumnReverse,
            _ => FlexDirection.Column
        };
    }
}
