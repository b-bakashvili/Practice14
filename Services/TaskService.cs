using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Practice14.Enums;

namespace TaskManagement.Services;

public class TaskService
{
    private List<TaskItem> tasks;
    private List<Log> logs;

    private FileService fileService;

    public TaskService()
    {
        fileService = new FileService();

        tasks = fileService.ReadTasks();
        logs = fileService.ReadLogs();
    }

    public void CreateTask(string title, string description)
    {
        TaskItem task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = title,
            Description = description,
            Status = Status.ToDo,
            CreatedAt = DateTime.Now
        };

        tasks.Add(task);

        fileService.WriteTasks(tasks);

        AddLog(task.Id, ActionType.Created, "Task Created");
    }

    public List<TaskItem> GetAllTasks()
    {
        return tasks;
    }

    public TaskItem GetTaskById(Guid id)
    {
        foreach (var task in tasks)
        {
            if (task.Id == id)
            {
                return task;
            }
        }

        return null;
    }

    public void UpdateTask(Guid id, string newTitle, string newDescription)
    {
        foreach (var task in tasks)
        {
            if (task.Id == id)
            {
                task.Title = newTitle;
                task.Description = newDescription;

                fileService.WriteTasks(tasks);

                AddLog(task.Id, ActionType.Updated, "Task Updated");

                return;
            }
        }
        Console.WriteLine("Task not found!");
    }

    public void ChangeStatus(Guid id, Status newStatus)
    {
        TaskItem task = null;

        foreach (var t in tasks)
        {
            if (t.Id == id)
            {
                task = t;
                break;
            }
        }

        if (task != null)
        {
            task.Status = newStatus;

            fileService.WriteTasks(tasks);

            AddLog(task.Id, ActionType.StatusChanged, "Status Changed");
        }
    }

    public void DeleteTask(Guid id)
    {
        TaskItem task = null;

        foreach (var t in tasks)
        {
            if (t.Id == id)
            {
                task = t;
                break;
            }
        }

        if (task != null)
        {
            tasks.Remove(task);

            fileService.WriteTasks(tasks);

            AddLog(task.Id, ActionType.Deleted, "Task Deleted");
        }
    }

    public List<TaskItem> FilterByStatus(Status status)
    {
        List<TaskItem> result = new List<TaskItem>();

        foreach (var task in tasks)
        {
            if (task.Status == status)
            {
                result.Add(task);
            }
        }

        return result;
    }

    public List<Log> GetLogsForTask(Guid taskId)
    {
        List<Log> result = new List<Log>();

        foreach (var log in logs)
        {
            if (log.TaskId == taskId)
            {
                result.Add(log);
            }
        }

        return result;
    }

    private void AddLog(Guid taskId, ActionType actionType, string message)
    {
        Log log = new Log
        {
            Id = Guid.NewGuid(),
            TaskId = taskId,
            ActionType = actionType,
            Message = message,
            TimeStamp = DateTime.Now
        };

        logs.Add(log);

        fileService.WriteLogs(logs);

        Console.WriteLine($"LOG: {actionType} - {message}");
    }
}