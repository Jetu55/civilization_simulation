public interface IMonitor
{
    public void Monitor();
    public float MonitorRunFrequency { get; }
}

public interface IRoutine
{
    void RunRoutine();
    float RunFrequency { get; }
}
