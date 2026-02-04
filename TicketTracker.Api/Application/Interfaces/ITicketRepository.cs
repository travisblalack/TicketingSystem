using TicketTracker.Api.Domain;

namespace TicketTracker.Api.Application.Interfaces;

public interface ITicketRepository
{
    Task<IReadOnlyList<Ticket>> SearchAsync(string? q, string? status, string? priority, int? assignedTo, int page, int pageSize);
    Task<Ticket?> GetByIdAsync(int id);
    Task<int> CreateAsync(Ticket ticket);
    Task UpdateAsync(Ticket ticket);
}
