using Dapper;
using TicketTracker.Api.Application.Interfaces;
using TicketTracker.Api.Domain;
using TicketTracker.Api.Infrastructure.Data;

namespace TicketTracker.Api.Infrastructure.Repositories;

public sealed class SqlTicketRepository : ITicketRepository
{
    private readonly DbConnectionFactory _factory;
    public SqlTicketRepository(DbConnectionFactory factory) => _factory = factory;

    public async Task<Ticket?> GetByIdAsync(int id)
    {
        const string sql = @"
SELECT
  id,
  title,
  description,
  status,
  priority,
  created_by AS CreatedBy,
  assigned_to AS AssignedTo,
  created_at AS CreatedAt,
  updated_at AS UpdatedAt
FROM tickets
WHERE id = @Id;";

        using var db = _factory.Create();
        var row = await db.QuerySingleOrDefaultAsync(sql, new { Id = id });
        return row is null ? null : MapTicket(row);
    }

    public async Task<IReadOnlyList<Ticket>> SearchAsync(string? q, string? status, string? priority, int? assignedTo, int page, int pageSize)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize is < 1 or > 100 ? 20 : pageSize;
        var offset = (page - 1) * pageSize;

        const string sql = @"
SELECT
  id,
  title,
  description,
  status,
  priority,
  created_by AS CreatedBy,
  assigned_to AS AssignedTo,
  created_at AS CreatedAt,
  updated_at AS UpdatedAt
FROM tickets
WHERE
    (@Q IS NULL OR title ILIKE '%' || @Q || '%' OR description ILIKE '%' || @Q || '%')
AND (@Status IS NULL OR status = @Status)
AND (@Priority IS NULL OR priority = @Priority)
AND (@AssignedTo IS NULL OR assigned_to = @AssignedTo)
ORDER BY updated_at DESC
LIMIT @PageSize OFFSET @Offset;";

        using var db = _factory.Create();
        var rows = await db.QueryAsync(sql, new
        {
            Q = string.IsNullOrWhiteSpace(q) ? null : q.Trim(),
            Status = string.IsNullOrWhiteSpace(status) ? null : status.Trim(),
            Priority = string.IsNullOrWhiteSpace(priority) ? null : priority.Trim(),
            AssignedTo = assignedTo,
            Offset = offset,
            PageSize = pageSize
        });

        return rows.Select(MapTicket).ToList();
    }

    public async Task<int> CreateAsync(Ticket ticket)
    {
        const string sql = @"
INSERT INTO tickets(title, description, status, priority, created_by, assigned_to, created_at, updated_at)
VALUES (@Title, @Description, @Status, @Priority, @CreatedBy, @AssignedTo, @CreatedAt, @UpdatedAt)
RETURNING id;";

        using var db = _factory.Create();
        return await db.ExecuteScalarAsync<int>(sql, new
        {
            ticket.Title,
            ticket.Description,
            Status = ticket.Status.ToString(),
            Priority = ticket.Priority.ToString(),
            ticket.CreatedBy,
            ticket.AssignedTo,
            CreatedAt = ticket.CreatedAt,
            UpdatedAt = ticket.UpdatedAt
        });
    }

    public async Task UpdateAsync(Ticket ticket)
    {
        const string sql = @"
UPDATE tickets
SET
  title = @Title,
  description = @Description,
  status = @Status,
  priority = @Priority,
  assigned_to = @AssignedTo,
  updated_at = @UpdatedAt
WHERE id = @Id;";

        using var db = _factory.Create();
        await db.ExecuteAsync(sql, new
        {
            ticket.Id,
            ticket.Title,
            ticket.Description,
            Status = ticket.Status.ToString(),
            Priority = ticket.Priority.ToString(),
            ticket.AssignedTo,
            UpdatedAt = ticket.UpdatedAt
        });
    }

    private static Ticket MapTicket(dynamic r)
        => new Ticket(
            id: (int)r.id,
            title: (string)r.title,
            description: (string)r.description,
            status: Enum.Parse<TicketStatus>((string)r.status, true),
            priority: Enum.Parse<Priority>((string)r.priority, true),
            createdBy: (int)r.createdby,
            assignedTo: (int?)r.assignedto,
            createdAt: (DateTime)r.createdat,
            updatedAt: (DateTime)r.updatedat
        );
}
