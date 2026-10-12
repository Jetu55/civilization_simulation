using System;

public class DelayedTimedAction : TimedAction
{
    private bool runAlready = false;
    public DelayedTimedAction(Action action, float secondsToWaitBetweenActions, float minRandomMultiplier = MIN_RANDOM_MULTIPLIER, float maxRandomMultiplier = MAX_RANDOM_MULTIPLIER) : base(action, secondsToWaitBetweenActions, minRandomMultiplier, maxRandomMultiplier)
    { }

    public override bool Run()
    {
        if (!runAlready)
        {
            action.Invoke();
            return true;
        }

        if (base.Run())
        {
            runAlready = true;
            return true;
        }

        return false;
    }
}