using System;

public class AutoTimedAction : TimedAction
{
    public AutoTimedAction(Action action, float secondsToWaitBetweenActions) : base(action, secondsToWaitBetweenActions)
    { }
}
