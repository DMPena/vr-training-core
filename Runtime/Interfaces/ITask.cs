namespace VRTraining.Core.Interfaces
{
    public enum TaskState
    {
        NotStarted,
        Running,
        Completed,
        Failed
    }

    public interface ITask
    {
        string TaskID { get; }           // <-- Add this line
        string TaskName { get; }
        string Description { get; }

        TaskState State { get; }
        bool IsCompleted { get; }
        bool IsOptional { get; }

        void StartTask();
        void CompleteTask();
        void FailTask();
        void ResetTask();

        event System.Action OnTaskCompleted;
        event System.Action OnTaskFailed;
    }
}

