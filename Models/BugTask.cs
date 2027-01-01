namespace TaskandProjectTracker.Models;

public class BugTask : TaskItems
{
    public BugTask(int id, string title, DateTime dueDate, Priority priority,
                   string assignee, WorkStatus status = WorkStatus.ToDo)
        : base(id, title, dueDate, priority, assignee, status) { }

    public override string GetSummary() => "[Bug]     " + base.GetSummary();
}
