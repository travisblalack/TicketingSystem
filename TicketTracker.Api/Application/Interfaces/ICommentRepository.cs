using TicketTracker.Api.Domain;

namespace TicketTracker.Api.Application.Interfaces;

public interface ICommentRepository
{
    Task<IReadOnlyList<Comment>> ListByTicketAsync(int ticketId);
    Task<int> CreateAsync(Comment comment);
}
