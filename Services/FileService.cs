using Practice14;
using Practice14.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagement.Services;

public class FileService
{
    private const string taskPath = "Tasks.txt";
    private const string logPath = "Logs.txt";

    public void WriteTasks(List<TaskItem> tasks)
    {
        List<string> lines = new List<string>();

        foreach (var task in tasks)
        {
            string line = $"{task.Id}|{task.Title}|{task.Description}|{task.Status}|{task.CreatedAt}";
            lines.Add(line);
        }

        File.WriteAllLines(taskPath, lines);
    }

    public List<TaskItem> ReadTasks()
    {
        List<TaskItem> tasks = new List<TaskItem>();

        if (!File.Exists(taskPath))
            return tasks;

        string[] lines = File.ReadAllLines(taskPath);

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] parts = line.Split('|');

            if (parts.Length < 5)
                continue;

            TaskItem task = new TaskItem
            {
                Id = Guid.Parse(parts[0]),
                Title = parts[1],
                Description = parts[2],
                Status = Enum.Parse<Status>(parts[3]),
                CreatedAt = DateTime.Parse(parts[4])
            };

            tasks.Add(task);
        }

        return tasks;
    }

    public void WriteLogs(List<Log> logs)
    {
        List<string> lines = new List<string>();

        foreach (var log in logs)
        {
            string line = $"{log.Id}|{log.TaskId}|{log.ActionType}|{log.Message}|{log.TimeStamp}";
            lines.Add(line);
        }

        File.WriteAllLines(logPath, lines);
    }

    public List<Log> ReadLogs()
    {
        List<Log> logs = new List<Log>();

        if (!File.Exists(logPath))
            return logs;

        string[] lines = File.ReadAllLines(logPath);

        foreach (var line in lines)
        {
            string[] parts = line.Split('|');

            Log log = new Log
            {
                Id = Guid.Parse(parts[0]),
                TaskId = Guid.Parse(parts[1]),
                ActionType = Enum.Parse<ActionType>(parts[2]),
                Message = parts[3],
                TimeStamp = DateTime.Parse(parts[4])
            };

            logs.Add(log);
        }

        return logs;
    }
}
