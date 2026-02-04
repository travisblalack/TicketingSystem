using TicketTracker.Api.Application;
using TicketTracker.Api.Domain;

namespace TicketTracker.Api.Application.Policies;

public sealed class StaffPolicy : IAccessPolicy
{
    public bool CanEditTicket(UserContext user, Ticket ticket)
        => user.Role is "Staff" or "Admin" || ticket.CreatedBy == user.UserId;
}
