namespace VRTraining.Core.Interfaces
{
    public interface ITask
    {
        string TaskName { get; }
        string Description { get; }

        bool IsCompleted { get; }
        bool IsOptional { get; }

        void StartTask();
        void CompleteTask();
        void FailTask();
        void ResetTask();
    }
}

