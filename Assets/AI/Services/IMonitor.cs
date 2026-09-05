public interface IMonitor
{
    public void Monitor();
    public float MonitorRunFrequency { get; }
}

public interface IRoutine
{
    public void RunRoutine();
    public float RunFrequency { get; }
}
