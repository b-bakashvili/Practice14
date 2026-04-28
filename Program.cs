using TaskManagement.Services;

// create TaskService object
TaskService taskService = new TaskService();

// create a list of tasks
var tasks = taskService.GetAllTasks();
if (tasks.Count == 0) 
{
    taskService.CreateTask("Title1", "Description1");
    tasks = taskService.GetAllTasks();
}

// -show tasks- (HERE)
foreach (var task in tasks)
{
    Console.WriteLine($"{task.Title} - {task.Status}"); // WILL OUTPUT "Title2", Status.InProgress ON 2nd RUN
}

// change status
var taskId = tasks[0].Id;

taskService.ChangeStatus(taskId, Status.InProgress);
tasks = taskService.GetAllTasks();

// update task - UPDATED TASK IS SAVED AFTER RUNNING PROGRAM:
// IN SHOW TASKS (FOREACH LOOP THAT SHOWS TASKS) WILL HAVE SAME OUTPUT BECAUSE TEXT IS SAVED in .TXT FILE.
taskService.UpdateTask(taskId, "Title2", "Desctiption2");
tasks = taskService.GetAllTasks();

// get logs for task
var logs = taskService.GetLogsForTask(taskId);