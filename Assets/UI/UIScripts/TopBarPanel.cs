using UnityEngine;
using UnityEngine.UIElements;

public class TopBarPanel : UIPanelBase
{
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

        Show();
    }

    void SetTimeScale(float timeScale)
    {
        Debug.LogWarning($"Most megy {timeScale}");
        Time.timeScale = timeScale;
    }
}
