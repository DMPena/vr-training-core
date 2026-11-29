namespace VRTraining.Core.Interfaces
{
    public interface ITask
    {
        string TaskID { get; }           // <-- Add this line
        string TaskName { get; }
        string Description { get; }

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

