using System;

public class ManualTimedAction : TimedAction
{
    private bool canRun = false;
    public ManualTimedAction(Action action, float secondsToWaitBetweenActions, float minRandomMultiplier = MIN_RANDOM_MULTIPLIER, float maxRandomMultiplier = MAX_RANDOM_MULTIPLIER) : base(action, secondsToWaitBetweenActions, minRandomMultiplier, maxRandomMultiplier)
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
