namespace VRTraining.Core.Interfaces
{
    public interface IProgressTracker
    {
        void RegisterTaskStart(string taskId);
        void RegisterTaskCompletion(string taskId);
        void RegisterTaskFailure(string taskId);

        int TasksCompleted { get; }
        int TasksFailed { get; }
        float ElapsedTime { get; }

        void ResetProgress();
    }
}
