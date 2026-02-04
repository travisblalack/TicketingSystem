namespace TicketTracker.Api.Domain;

public sealed class Ticket
{
    public int Id { get; private set; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public TicketStatus Status { get; private set; }
    public Priority Priority { get; private set; }
    public int CreatedBy { get; private set; }
    public int? AssignedTo { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public Ticket(int id, string title, string description, TicketStatus status, Priority priority,
        int createdBy, int? assignedTo, DateTime createdAt, DateTime updatedAt)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title is required.");
        if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Description is required.");
        if (createdBy <= 0) throw new ArgumentException("Invalid CreatedBy.");

        Id = id;
        Title = title.Trim();
        Description = description.Trim();
        Status = status;
        Priority = priority;
        CreatedBy = createdBy;
        AssignedTo = assignedTo;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public void AssignTo(int userId)
    {
        if (userId <= 0) throw new ArgumentException("Invalid userId.");
        AssignedTo = userId;

        if (Status == TicketStatus.Open)
            Status = TicketStatus.InProgress;

        Touch();
    }

    public void Close(string reason)
    {
        if (Status == TicketStatus.Closed) return;
        if (string.IsNullOrWhiteSpace(reason)) throw new ArgumentException("Close reason is required.");
        Status = TicketStatus.Closed;
        Touch();
    }

    public void Reopen()
    {
        if (Status != TicketStatus.Closed) return;
        Status = TicketStatus.Open;
        Touch();
    }

    public void UpdateDetails(string title, string description, Priority priority)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title is required.");
        if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Description is required.");
        Title = title.Trim();
        Description = description.Trim();
        Priority = priority;
        Touch();
    }

    private void Touch() => UpdatedAt = DateTime.UtcNow;
}
