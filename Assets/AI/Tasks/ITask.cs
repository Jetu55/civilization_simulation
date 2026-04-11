using System;

public interface ITask
{
    int Priority { get; }
    bool IsCompleted { get; }
    void Start(ITaskSubmitter submitter);
    void Cancel();
    ICitizenTask CloneTask();
}

public interface ICitizenTask : ITask
{
    void UpdateTask(CitizenEntity executor, CitizenTaskContext context);
    event Action<ICitizenTask, TaskResult> OnTaskEnded;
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
