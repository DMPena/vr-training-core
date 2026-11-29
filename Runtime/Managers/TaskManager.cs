using System.Collections.Generic;
using UnityEngine;
using VRTraining.Core.Interfaces;

namespace VRTraining.Core.Managers
{
    public class TaskManager : MonoBehaviour
    {
        [Header("External References")]
        [SerializeField] private MonoBehaviour moduleSource; 
        [SerializeField] private MonoBehaviour modeProviderSource; 
        [SerializeField] private MonoBehaviour feedbackSource;

        private IModule module;
        private ITrainingModeProvider modeProvider;
        private IFeedback feedback;

        private List<ITask> tasks = new();
        private int currentTaskIndex = 0;

        private bool isRunning = false;

        private void Awake()
        {
            // Cast safely
            module = moduleSource as IModule;
            modeProvider = modeProviderSource as ITrainingModeProvider;
            feedback = feedbackSource as IFeedback;
            if (module == null || modeProvider == null || feedback == null)
            {
                Debug.LogError("TaskManager: One or more components are not set up properly.");
                enabled = false;
                return;
            }
            tasks = module.GetAllTasks();
            
        }

        private void Start()
        {
            SetModeProviderForTasks(tasks, modeProviderSource, modeProvider);
            foreach (var task in tasks)
            {
                task.OnTaskCompleted += OnTaskCompletedHandler;
                task.OnTaskFailed +=  OnTaskFailedHandler;
                // Debug.Log($"TaskManager: Loaded task - {task.TaskName}: {task.Description}");
            }
            StartModule();
        }
        public void StartModule()
        {
            if (tasks == null || tasks.Count == 0)
            {
                Debug.LogWarning("TaskManager: No tasks found.");
                return;
            }

            currentTaskIndex = 0;
            isRunning = true;

            module.StartModule();
            StartCurrentTask();
        }

        private void StartCurrentTask()
        {
            if (currentTaskIndex < tasks.Count)
            {
                var task = tasks[currentTaskIndex];
                // task.OnTaskCompleted += OnTaskCompletedHandler;
                task.StartTask();
            }
            else
            {
                EndModule();
            }
        }

        public void CompleteCurrentTask()
        {
            if (!isRunning) return;

            tasks[currentTaskIndex].CompleteTask();
        }

        public void FailCurrentTask()
        {
            if (!isRunning || currentTaskIndex >= tasks.Count) return;

            var task = tasks[currentTaskIndex];
            task.FailTask();
        }

        private void OnTaskCompletedHandler()
        {
            if (!isRunning || currentTaskIndex >= tasks.Count ||
                tasks[currentTaskIndex].State != TaskState.Completed)
                return;

            AdvanceToNextTask();
        }

        private void OnTaskFailedHandler()
        {
            if (!isRunning || currentTaskIndex >= tasks.Count ||
                tasks[currentTaskIndex].State != TaskState.Failed || modeProvider.AllowRetry)
                return;

            AdvanceToNextTask();
        }

        private void AdvanceToNextTask()
        {
            var task = tasks[currentTaskIndex];
            task.OnTaskCompleted -= OnTaskCompletedHandler;
            task.OnTaskFailed -= OnTaskFailedHandler;
            currentTaskIndex++;

            if (currentTaskIndex < tasks.Count)
                StartCurrentTask();
            else
                EndModule();
        }

        public void ResetModule()
        {
            foreach (var task in tasks)
            {
                task.ResetTask();
                task.OnTaskCompleted -= OnTaskCompletedHandler;
                task.OnTaskCompleted += OnTaskCompletedHandler;
                task.OnTaskFailed -= OnTaskFailedHandler;
                task.OnTaskFailed += OnTaskFailedHandler;
            }

            currentTaskIndex = 0;
            isRunning = true;
            StartCurrentTask();
        }

        private void EndModule()
        {
            isRunning = false;
            module.EndModule();
            feedback.ShowSuccessFeedback("Training Complete!");
        }

        private void OnDestroy()
        {
            // Unsubscribe to prevent memory leaks
            foreach (var task in tasks)
            {
                task.OnTaskCompleted -= OnTaskCompletedHandler;
                task.OnTaskFailed -= OnTaskFailedHandler;
            }
        }

        private void SetModeProviderForTasks(IEnumerable<ITask> tasks, MonoBehaviour modeProviderSource, ITrainingModeProvider modeProvider)
        {
            foreach (var task in tasks)
            {
                if (task is AbstractTask abstractTask)
                {
                    abstractTask.SetModeProvider(modeProviderSource, modeProvider);
                }
            }
        }
    }
}
