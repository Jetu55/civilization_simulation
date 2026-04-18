using System;

public interface ITask
{
    int Priority { get; }
    bool IsCompleted { get; }
    void Start(ITaskSubmitter submitter);
    void Cancel();
}

public interface ICitizenTask : ITask
{
    void UpdateTask(CitizenEntity executor, CitizenTaskContext context);
    event Action<ICitizenTask, TaskResult> OnTaskEnded;
    ICitizenTask CloneTask();
    bool CanBeDoneByCitizen(CitizenEntity citizen);
}

public interface ICivilizationTask : ITask
{
    void UpdateTask(Civilization executor);
    event Action<ICivilizationTask, TaskResult> OnTaskEnded;
    ICivilizationTask CloneTask();
}

public interface ITaskSubmitter
{
    void AddCitizenTask(ICitizenTask task);
    void AddCivilizationTask(ICivilizationTask task);
}

public interface ITaskProvider
{
    bool TryGetNextCitizenTask(CitizenEntity citizen, out ICitizenTask task);
    bool TryGetNextCivilizationTask(out ICivilizationTask task);
}
