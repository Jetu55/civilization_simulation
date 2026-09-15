using System;

public class AutoTimedAction : TimedAction
{
    public AutoTimedAction(Action action, float secondsToWaitBetweenActions, float minRandomMultiplier = MIN_RANDOM_MULTIPLIER, float maxRandomMultiplier = MAX_RANDOM_MULTIPLIER) : base(action, secondsToWaitBetweenActions, minRandomMultiplier, maxRandomMultiplier)
    { }
}
