using TaskandProjectTracker.Models;

namespace TaskandProjectTracker.Models;

public class FeatureTask : TaskItems
{
    public FeatureTask(int id, string title, DateTime dueDate, Priority priority,
                       string assignee, WorkStatus status = WorkStatus.ToDo)
        : base(id, title, dueDate, priority, assignee, status) { }

    public override string GetSummary() => "[Feature] " + base.GetSummary();
}
