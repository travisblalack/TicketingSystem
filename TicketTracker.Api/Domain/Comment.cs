namespace TicketTracker.Api.Domain;

public sealed class Comment
{
    public int Id { get; private set; }
    public int TicketId { get; private set; }
    public int AuthorId { get; private set; }
    public string Body { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public Comment(int id, int ticketId, int authorId, string body, bool isDeleted, DateTime createdAt, DateTime updatedAt)
    {
        if (ticketId <= 0) throw new ArgumentException("Invalid ticketId.");
        if (authorId <= 0) throw new ArgumentException("Invalid authorId.");
        if (string.IsNullOrWhiteSpace(body)) throw new ArgumentException("Body is required.");

        Id = id;
        TicketId = ticketId;
        AuthorId = authorId;
        Body = body.Trim();
        IsDeleted = isDeleted;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public void Edit(string body)
    {
        if (IsDeleted) throw new InvalidOperationException("Cannot edit a deleted comment.");
        if (string.IsNullOrWhiteSpace(body)) throw new ArgumentException("Body is required.");
        Body = body.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void SoftDelete()
    {
        if (IsDeleted) return;
        IsDeleted = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
