using System;

public interface ITask
{
    string Name { get; }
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

public interface ITaskSubmitter
{
    void AddCitizenTask(ICitizenTask task);
}

public interface ITaskProvider
{
    bool TryGetNextCitizenTask(CitizenEntity citizen, out ICitizenTask task);
}
