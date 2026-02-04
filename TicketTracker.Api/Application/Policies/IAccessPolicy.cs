using TicketTracker.Api.Application;
using TicketTracker.Api.Domain;

namespace TicketTracker.Api.Application.Policies;

public interface IAccessPolicy
{
    bool CanEditTicket(UserContext user, Ticket ticket);
}
