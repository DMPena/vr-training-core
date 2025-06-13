namespace VRTraining.Core.Interfaces
{
    public interface ITask
    {
        string TaskName { get; }
        string Description { get; }
        bool IsCompleted { get; }

        void StartTask();
        void CompleteTask();
        void ResetTask();
    }
}
