using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

public class UIElementPool<T> where T : VisualElement
{
    readonly VisualElement parentContainer;
    readonly Func<T> factory;
    readonly List<T> pool = new List<T>();

    public UIElementPool(VisualElement parentContainer, Func<T> factory)
    {
        this.parentContainer = parentContainer ?? throw new ArgumentNullException(nameof(parentContainer));
        this.factory = factory ?? throw new ArgumentNullException(nameof(factory));
    }

    public IReadOnlyList<T> PrepareActiveElements(int activeCount)
    {
        while(pool.Count < activeCount)
        {
            T newElement = factory.Invoke();
            pool.Add(newElement);
            parentContainer.Add(newElement);
        }

        for(int i = 0; i < pool.Count; i++)
        {
            pool[i].style.display = (i < activeCount) ? DisplayStyle.Flex : DisplayStyle.None;
        }

        return pool;
    }
}
