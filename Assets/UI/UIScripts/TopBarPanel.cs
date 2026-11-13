using UnityEngine;
using UnityEngine.UIElements;
using System;

public class TopBarPanel : UIPanelBase
{
    readonly UIEvents uiEvents;
    public TopBarPanel(UIEvents uiEvents)
    {
        this.uiEvents = uiEvents ?? throw new ArgumentNullException(nameof(uiEvents));
    }

    protected override void OnBuildUI()
    {
        Root.Clear();
        Root.style.flexDirection = FlexDirection.Row;

        Button pause = new Button(() => SetTimeScale(0)) { text = "Pause" };
        Root.Add(pause);

        Button x1 = new Button(() => SetTimeScale(1)) { text = "x1" };
        Root.Add(x1);

        Button x2 = new Button(() => SetTimeScale(2)) { text = "x2" };
        Root.Add(x2);

        Button x3 = new Button(() => SetTimeScale(3)) { text = "x3" };
        Root.Add(x3);

        Button x5 = new Button(() => SetTimeScale(5)) { text = "x5" };
        Root.Add(x5);

        Button x10 = new Button(() => SetTimeScale(10)) { text = "x10" };
        Root.Add(x10);

        Button fullTerritory = new Button(() => uiEvents.Territory.InvokeFullTerritoryPressed()) { text = "Full Territory" };
        Root.Add(fullTerritory);

        Button borderTerritory = new Button(() => uiEvents.Territory.InvokeBorderTerritoryPressed()) { text = "Border Territory" };
        Root.Add(borderTerritory);

        Show();
    }

    void SetTimeScale(float timeScale)
    {
        Debug.LogWarning($"Most megy {timeScale}");
        Time.timeScale = timeScale;
    }
}
