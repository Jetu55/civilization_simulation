using System;
using UnityEngine;
using Random = UnityEngine.Random;

public abstract class TimedAction
{
    private Action action;
    private float startTime;
    private float endTime;
    private float secondsToWaitBetweenActions;

    private float minRandomMultiplier = 0.9f;
    private float maxRandomMultiplier = 1.1f;

    public TimedAction(Action action, float secondsToWaitBetweenActions)
    {
        this.action = action;
        this.secondsToWaitBetweenActions = secondsToWaitBetweenActions;
        SetTime();
    }

    public virtual bool Run()
    {
        if (Time.realtimeSinceStartup < endTime) return false;

        SetTime();
        action();
        return true;
    }

    public void SetMinRandomMultiplier(float minMultiplier)
    {
        minRandomMultiplier = minMultiplier;
    }

    public void SetMaxRandomMultiplier(float maxMultiplier)
    {
        maxRandomMultiplier = maxMultiplier;
    }

    protected virtual void SetTime()
    {
        startTime = Time.realtimeSinceStartup;
        float randomizedTime = Random.Range(minRandomMultiplier, maxRandomMultiplier) * secondsToWaitBetweenActions;
        endTime = startTime + randomizedTime;
    }
}
