using System.Text.Json.Serialization;
using TaskandProjectTracker.Models;

namespace TaskandProjectTracker.Models;

// Abstract base class. The attributes let JSON reload the correct subclass.
[JsonDerivedType(typeof(BugTask), "bug")]
[JsonDerivedType(typeof(FeatureTask), "feature")]
public abstract class TaskItems
{
    public int Id { get; }
    public string Title { get; }
    public DateTime DueDate { get; }
    public Priority Priority { get; }
    public string Assignee { get; }
    public WorkStatus Status { get; private set; }   // encapsulation

    protected TaskItems(int id, string title, DateTime dueDate, Priority priority,
                       string assignee, WorkStatus status)
    {
        if (id <= 0) throw new ArgumentException("ID must be a positive number.");
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title cannot be blank.");
        if (string.IsNullOrWhiteSpace(assignee)) throw new ArgumentException("Assignee cannot be blank.");
        if (!Enum.IsDefined(priority)) throw new ArgumentException("Invalid priority.");

        Id = id;
        Title = title.Trim();
        DueDate = dueDate.Date;
        Priority = priority;
        Assignee = assignee.Trim();
        ChangeStatus(status);
    }
     
    public void ChangeStatus(WorkStatus status)
    {
        if (!Enum.IsDefined(status)) throw new ArgumentException("Invalid status.");
        Status = status;
    }

    // Polymorphism: subclasses override this.
    public virtual string GetSummary() =>
        $"#{Id} {Title} | due {DueDate:yyyy-MM-dd} | {Priority} | {Status} | {Assignee}";
}

