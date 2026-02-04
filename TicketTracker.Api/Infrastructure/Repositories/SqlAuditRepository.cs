using Dapper;
using TicketTracker.Api.Application.Interfaces;
using TicketTracker.Api.Infrastructure.Data;

namespace TicketTracker.Api.Infrastructure.Repositories;

public sealed class SqlAuditRepository : IAuditRepository
{
    private readonly DbConnectionFactory _factory;
    public SqlAuditRepository(DbConnectionFactory factory) => _factory = factory;

    public async Task InsertAsync(int ticketId, int actorId, string action, string? oldValue, string? newValue)
    {
        const string sql = @"
INSERT INTO ticket_audit(ticket_id, actor_id, action, old_value, new_value, created_at)
VALUES (@TicketId, @ActorId, @Action, @OldValue, @NewValue, NOW());";

        using var db = _factory.Create();
        await db.ExecuteAsync(sql, new
        {
            TicketId = ticketId,
            ActorId = actorId,
            Action = action,
            OldValue = oldValue,
            NewValue = newValue
        });
    }
}
