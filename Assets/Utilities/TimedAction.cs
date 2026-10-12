using System;
using UnityEngine;
using Random = UnityEngine.Random;

public abstract class TimedAction
{
    protected Action action;
    private float startTime;
    private float endTime;
    private float secondsToWaitBetweenActions;

    private float minRandomMultiplier;
    private float maxRandomMultiplier;

    protected const float MIN_RANDOM_MULTIPLIER = 0.9f;
    protected const float MAX_RANDOM_MULTIPLIER = 1.1f;

    public TimedAction(Action action, float secondsToWaitBetweenActions, float minRandomMultiplier = MIN_RANDOM_MULTIPLIER, float maxRandomMultiplier = MAX_RANDOM_MULTIPLIER)
    {
        this.action = action;
        this.secondsToWaitBetweenActions = secondsToWaitBetweenActions;
        this.minRandomMultiplier = minRandomMultiplier;
        this.maxRandomMultiplier = maxRandomMultiplier;
        SetTime();
    }

    public virtual bool Run()
    {
        if (Time.time < endTime) return false;

        SetTime();
        action();
        return true;
    }

    public void SetMinRandomMultiplier(float minMultiplier)
    {
        if(minMultiplier < 0.001f)
        {
            Debug.LogError("[TimedAction] minMultiplier is too small. (<0.001f)");
            return;
        }
        minRandomMultiplier = minMultiplier;
    }

    public void SetMaxRandomMultiplier(float maxMultiplier)
    {
        maxRandomMultiplier = maxMultiplier;
    }

    public void SetMinMaxRandomMultiplier(float minMultiplier, float maxMultiplier)
    {
        SetMinRandomMultiplier(minMultiplier);
        SetMaxRandomMultiplier(maxMultiplier);
    }

    protected virtual void SetTime()
    {
        startTime = Time.time;
        float randomizedTime = Random.Range(minRandomMultiplier, maxRandomMultiplier) * secondsToWaitBetweenActions;
        endTime = startTime + randomizedTime;
    }
}
