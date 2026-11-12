using UnityEngine;
using UnityEngine.UIElements;

public class ContentBox : VisualElement
{
    public ContentBox()
    {
        AddToClassList("content-box");
    }

    public ContentBox(VisualElement content) : this()
    {
        Add(content);
    }
}
