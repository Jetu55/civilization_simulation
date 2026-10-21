using UnityEngine;
using UnityEngine.UIElements;

public class UIInputBlocker
{
    readonly UIDocument uiDocument;

    public UIInputBlocker(UIDocument uiDocument)
    {
        this.uiDocument = uiDocument;
    }

    public bool IsPointerOverUI()
    {
        if (uiDocument == null || uiDocument.rootVisualElement == null) return false;

        IPanel panel = uiDocument.rootVisualElement.panel;
        if (panel == null) return false;

        // 1. Input.mousePosition: bal-alsó sarok (0,0)
        // 2. ScreenToPanel: átváltja a UI Toolkit koordinátarendszerébe (bal-felső sarok (0,0) + DPI skálázás!)
        Vector2 screenPos = Input.mousePosition;
        screenPos.y = Screen.height - screenPos.y; // Y tengely megfordítása!

        Vector2 panelPos = RuntimePanelUtils.ScreenToPanel(panel, screenPos);

        // A Pick visszaadja a legfelső olyan VisualElementet, aminek a PickingMode-ja Position!
        VisualElement picked = panel.Pick(panelPos);
        return picked != null && picked != uiDocument.rootVisualElement;
    }
}