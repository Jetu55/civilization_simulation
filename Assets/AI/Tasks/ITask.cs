public interface ITask
{
    int Priority { get; }
    bool IsCompleted { get; }
    void Cancel();
}

public interface ICitizenTask : ITask
{
    void UpdateTask(CitizenEntity executor, CitizenTaskContext context);
}

public interface ICivilizationTask : ITask
{
    void UpdateTask(Civilization executor);
}

public interface ITaskSubmitter
{
    void AddCitizenTask(ICitizenTask task);
    void AddCivilizationTask(ICivilizationTask task);
}

public interface ITaskProvider
{
    bool TryGetNextCitizenTask(CitizenEntity citizen, out ICitizenTask task);
}
