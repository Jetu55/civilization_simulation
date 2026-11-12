using UnityEngine;
using UnityEngine.UIElements;

public class UIInputBlocker
{
    VisualElement rootElement;

    public void SetRoot(VisualElement root)
    {
        rootElement = root;
    }

    public bool IsPointerOverUI()
    {
        IPanel panel = rootElement?.panel;
        if (panel == null) return false;

        Vector2 screenPos = Input.mousePosition;
        screenPos.y = Screen.height - screenPos.y;

        Vector2 panelPos = RuntimePanelUtils.ScreenToPanel(panel, screenPos);

        VisualElement picked = panel.Pick(panelPos);
        return picked != null && picked != rootElement;
    }
}