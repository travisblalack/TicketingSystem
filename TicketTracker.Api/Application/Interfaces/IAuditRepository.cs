namespace TicketTracker.Api.Application.Interfaces;

public interface IAuditRepository
{
    Task InsertAsync(int ticketId, int actorId, string action, string? oldValue, string? newValue);
}
