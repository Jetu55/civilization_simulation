using System;

public class ManualTimedAction : TimedAction
{
    private bool canRun = false;
    public ManualTimedAction(Action action, float secondsToWaitBetweenActions) : base(action, secondsToWaitBetweenActions)
    { }

    public override bool Run()
    {
        if (!canRun) return false;

        bool result = base.Run();

        if (result)
        {
            canRun = false;
            return true;
        }
        else return false;
    }

    public void Activate()
    {
        canRun = true;
    }

    public void Deactivate()
    {
        canRun = false;
    }
}
