using TaskandProjectTracker.Algorithms;
using TaskandProjectTracker.Data;
using TaskandProjectTracker.Models;
using TaskandProjectTracker.Services;
using TaskandProjectTracker.Algorithms;
using TaskandProjectTracker.Data;
using TaskandProjectTracker.Models;
using TaskTracker.Data;

namespace TaskandProjectTracker.Services;

public class TaskManager
{
    private readonly ITaskRepository repository;
    private readonly List<TaskItem> tasks;

    public TaskManager(ITaskRepository repository)
    {
        this.repository = repository;
        tasks = repository.Load();
    }

    public IReadOnlyList<TaskItem> Tasks => tasks;

    public void AddTask(TaskItem task)
    {
        if (tasks.Any(t => t.Id == task.Id))
            throw new InvalidOperationException($"ID {task.Id} already exists.");
        tasks.Add(task);
        Save();
        Logger.Instance.Write($"Created task {task.Id}: {task.Title}");
    }

    public void UpdateStatus(int id, WorkStatus status)
    {
        TaskItem task = FindById(id) ?? throw new KeyNotFoundException($"No task with ID {id}.");
        task.ChangeStatus(status);
        Save();
        Logger.Instance.Write($"Task {id} status changed to {status}");
    }

    public void DeleteTask(int id)
    {
        TaskItem task = FindById(id) ?? throw new KeyNotFoundException($"No task with ID {id}.");
        tasks.Remove(task);
        Save();
        Logger.Instance.Write($"Deleted task {id}");
    }

    public TaskItem? FindById(int id)
    {
        // Binary search needs sorted data, so sort a copy by ID first.
        var sorted = new List<TaskItem>(tasks);
        InsertionSort.Sort(sorted, (a, b) => a.Id.CompareTo(b.Id));
        return BinarySearch.FindById(sorted, id);
    }

    // Strategy pattern: the caller chooses how to sort.
    public List<TaskItem> SortTasks(ISortStrategy strategy)
    {
        var copy = new List<TaskItem>(tasks);
        strategy.Sort(copy);
        return copy;
    }

    public void Save() => repository.Save(tasks);
}
