using Newtonsoft.Json;
using ProjectManagementSystem.Task;
using System;
using System.Collections.Generic;
using System.IO;

public class TaskRepository
{
    private readonly string _filePath;
    private static readonly Lazy<TaskRepository> _instance =
        new Lazy<TaskRepository>(() => new TaskRepository());

    public static TaskRepository Instance => _instance.Value;
    public TaskRepository(string filePath = "tasks.json")
    {
        _filePath = filePath;

        if (!File.Exists(_filePath))
        {
            File.WriteAllText(_filePath, "[]");
        }
    }

    public void AddNewTaks(UserTask task)
    {
        var tasks = GetAllTasks();
        tasks.Add(task);
        SaveTasks(tasks);
    }
    public List<UserTask> GetAllTasks()
    {
        string jsonString = File.ReadAllText(_filePath);

        var tasks = JsonConvert.DeserializeObject<List<UserTask>>(jsonString);

        return tasks ?? new List<UserTask>();
    }

    public void SaveTasks(List<UserTask> tasks)
    {
        if (tasks == null)
            throw new ArgumentNullException(nameof(tasks));

        string jsonString = JsonConvert.SerializeObject(tasks, Formatting.Indented);

        File.WriteAllText(_filePath, jsonString);
    }
    public void SaveTask(UserTask task)
    {
        var allTasks = GetAllTasks();
        var indexTask = allTasks.FindIndex(x=> x.TaskId == task.TaskId);
        if (indexTask == -1) AddNewTaks(task);
        else
        {
            allTasks[indexTask] = task;
            SaveTasks(allTasks);
        }
    }
}