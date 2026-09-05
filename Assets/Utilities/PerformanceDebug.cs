using UnityEngine;

public class PerformanceDebug
{
    float startTime = -1;
    float totalTime = 0;
    int collectionSamples = -1;
    int iterations = 0;

    bool finished = false;

    public PerformanceDebug(int collectionSamples)
    {
        this.collectionSamples = collectionSamples;
    }

    public void Start()
    {
        if (finished || startTime >= 0) return;
        startTime = Time.realtimeSinceStartup;
    }

    public bool End()
    {
        if (finished) return true;
        totalTime += (Time.realtimeSinceStartup - startTime);
        startTime = -1;
        iterations++;
        if (iterations >= collectionSamples)
        {
            Debug.Log($"Average time for iteration to complete: {(totalTime/iterations)}s");
            Debug.Log($"Complete time for iteration to complete: {totalTime}");
            finished = true;
            return true;
        }
        return false;
    }

    public void Reset()
    {
        startTime = -1;
        iterations = 0;
        totalTime = 0;
        finished = false;
    }
}
