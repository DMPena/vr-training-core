using System.Collections.Generic;

namespace VRTraining.Core.Interfaces
{
    public interface IModule
    {
        string ModuleName { get; }
        string ModuleID { get; }
        ModuleType ModuleType { get; } // Training or Exam

        List<ITask> GetAllTasks();
        void StartModule();
        void EndModule();
    }

    public enum ModuleType
    {
        Training,
        Exam
    }
}
