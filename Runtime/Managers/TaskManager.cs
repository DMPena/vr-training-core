using System.Collections.Generic;
using UnityEngine;
using VRTraining.Core.Interfaces;

namespace VRTraining.Core.Managers
{
    public class TaskManager : MonoBehaviour
    {
        [SerializeField] private List<MonoBehaviour> taskComponents;

        private List<ITask> tasks = new();

        private int currentTaskIndex = 0;

        private void Awake()
        {
            foreach (var task in taskComponents)
            {
                if (task is ITask iTask)
                    tasks.Add(iTask);
            }
        }

        public void StartTraining()
        {
            if (tasks.Count == 0) return;
            currentTaskIndex = 0;
            tasks[currentTaskIndex].StartTask();
        }

        public void CompleteCurrentTask()
        {
            if (currentTaskIndex >= tasks.Count) return;

            tasks[currentTaskIndex].CompleteTask();

            currentTaskIndex++;
            if (currentTaskIndex < tasks.Count)
                tasks[currentTaskIndex].StartTask();
            else
                Debug.Log("All tasks completed!");
        }

        public void ResetAllTasks()
        {
            foreach (var task in tasks)
                task.ResetTask();

            currentTaskIndex = 0;
        }
    }
}
