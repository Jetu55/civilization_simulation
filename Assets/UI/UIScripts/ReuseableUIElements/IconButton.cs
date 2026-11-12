using System;
using UnityEngine;
using UnityEngine.UIElements;

public class IconButton : Button
{
    public IconButton(Sprite icon, string title, Action onClick) : base(onClick)
    {
        style.backgroundImage = new StyleBackground(icon);
        AddToClassList("icon-button");

        VisualElement background = new VisualElement();
        background.AddToClassList("icon-button-background-darkness");
        Add(background);

        VisualElement textContainer = new VisualElement();
        textContainer.AddToClassList("icon-button-text-container");
        background.Add(textContainer);

        Label text = new Label(title);
        text.AddToClassList("icon-button-text");
        textContainer.Add(text);
    }
}
