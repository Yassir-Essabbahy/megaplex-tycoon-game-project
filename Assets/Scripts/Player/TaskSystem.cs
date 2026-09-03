using System;
using System.Collections.Generic;
using UnityEngine;

namespace MegaPlexMania
{
    public enum TaskType
    {
        ServeCustomers,
        FixMachines,
        CleanMesses,
        CollectMoney,
        BuildZone
    }

    [Serializable]
    public class Task
    {
        public string taskId;
        public string description;
        public TaskType taskType;
        public int targetCount;
        public int currentCount;
        public int rewardMoney;
        public bool isCompleted;
    }

    /// <summary>
    /// Singleton manager that handles generation, tracking, and completion of player tasks.
    /// </summary>
    public class TaskSystem : MonoBehaviour
    {
        public static TaskSystem Instance { get; private set; }

        [Header("Settings")]
        [SerializeField] private int maxActiveTasks = 3;
        [SerializeField] private int currentDay = 1; // Example stat used for scaling rewards

        public List<Task> ActiveTasks { get; private set; } = new List<Task>();

        public event Action<Task> OnTaskAdded;
        public event Action<Task> OnTaskUpdated;
        public event Action<Task> OnTaskCompleted;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            // Auto-generate initial tasks
            for (int i = 0; i < maxActiveTasks; i++)
            {
                GenerateRandomTask();
            }
        }

        /// <summary>
        /// Generates a new random task and adds it to the active tasks list.
        /// </summary>
        public void GenerateRandomTask()
        {
            if (ActiveTasks.Count >= maxActiveTasks) return;

            TaskType randomType = (TaskType)UnityEngine.Random.Range(0, Enum.GetValues(typeof(TaskType)).Length);
            int target = UnityEngine.Random.Range(3, 10 + currentDay);
            int reward = target * UnityEngine.Random.Range(10, 20) * currentDay;

            Task newTask = new Task
            {
                taskId = Guid.NewGuid().ToString(),
                taskType = randomType,
                targetCount = target,
                currentCount = 0,
                rewardMoney = reward,
                isCompleted = false,
                description = GetDescriptionForType(randomType, target)
            };

            ActiveTasks.Add(newTask);
            OnTaskAdded?.Invoke(newTask);
        }

        private string GetDescriptionForType(TaskType type, int amount)
        {
            return type switch
            {
                TaskType.ServeCustomers => $"Serve {amount} customers",
                TaskType.FixMachines => $"Fix {amount} broken machines",
                TaskType.CleanMesses => $"Clean up {amount} messes",
                TaskType.CollectMoney => $"Collect ${amount * 10}", // amount scaled as a representation
                TaskType.BuildZone => $"Build {amount} new zones",
                _ => $"Complete {amount} tasks"
            };
        }

        /// <summary>
        /// Updates progress for all active tasks of the specified type.
        /// </summary>
        /// <param name="type">The type of task to increment.</param>
        /// <param name="amount">The amount to increase the current count by.</param>
        public void UpdateTaskProgress(TaskType type, int amount = 1)
        {
            for (int i = ActiveTasks.Count - 1; i >= 0; i--)
            {
                Task task = ActiveTasks[i];
                if (task.taskType == type && !task.isCompleted)
                {
                    task.currentCount += amount;
                    if (task.currentCount >= task.targetCount)
                    {
                        task.currentCount = task.targetCount;
                        CompleteTask(task);
                    }
                    else
                    {
                        OnTaskUpdated?.Invoke(task);
                    }
                }
            }
        }

        /// <summary>
        /// Completes a task, awards money, and generates a replacement.
        /// </summary>
        private void CompleteTask(Task task)
        {
            task.isCompleted = true;
            OnTaskCompleted?.Invoke(task);
            
            if (EconomyManager.Instance != null)
                EconomyManager.Instance.AddMoney(task.rewardMoney);

            ActiveTasks.Remove(task);
            
            // Generate a replacement task to always keep the maximum active
            GenerateRandomTask();
        }
    }
}
