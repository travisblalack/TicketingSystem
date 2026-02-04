using TicketTracker.Api.Application.Dtos;
using TicketTracker.Api.Application.Interfaces;
using TicketTracker.Api.Application.Policies;
using TicketTracker.Api.Domain;

namespace TicketTracker.Api.Application.Services;

public sealed class TicketService
{
    private readonly ITicketRepository _tickets;
    private readonly IAuditRepository _audit;
    private readonly IAccessPolicy _policy;

    public TicketService(ITicketRepository tickets, IAuditRepository audit, IAccessPolicy policy)
    {
        _tickets = tickets;
        _audit = audit;
        _policy = policy;
    }

    public Task<IReadOnlyList<Ticket>> SearchAsync(string? q, string? status, string? priority, int? assignedTo, int page, int pageSize)
        => _tickets.SearchAsync(q, status, priority, assignedTo, page, pageSize);

    public async Task<Ticket> GetAsync(int id)
        => await _tickets.GetByIdAsync(id) ?? throw new KeyNotFoundException("Ticket not found.");

    public async Task<int> CreateAsync(TicketCreateDto dto, UserContext user)
    {
        var priority = Enum.Parse<Priority>(dto.Priority, ignoreCase: true);
        var now = DateTime.UtcNow;

        var ticket = new Ticket(
            id: 0,
            title: dto.Title,
            description: dto.Description,
            status: TicketStatus.Open,
            priority: priority,
            createdBy: user.UserId,
            assignedTo: null,
            createdAt: now,
            updatedAt: now
        );

        var id = await _tickets.CreateAsync(ticket);
        await _audit.InsertAsync(id, user.UserId, "TicketCreated", null, $"Title={ticket.Title};Priority={ticket.Priority}");
        return id;
    }

    public async Task UpdateAsync(int id, TicketUpdateDto dto, UserContext user)
    {
        var ticket = await GetAsync(id);
        if (!_policy.CanEditTicket(user, ticket)) throw new UnauthorizedAccessException("Not allowed.");

        var oldValue = $"Title={ticket.Title};DescLen={ticket.Description.Length};Priority={ticket.Priority}";
        ticket.UpdateDetails(dto.Title, dto.Description, Enum.Parse<Priority>(dto.Priority, true));

        await _tickets.UpdateAsync(ticket);
        var newValue = $"Title={ticket.Title};DescLen={ticket.Description.Length};Priority={ticket.Priority}";
        await _audit.InsertAsync(id, user.UserId, "TicketUpdated", oldValue, newValue);
    }

    public async Task AssignAsync(int id, TicketAssignDto dto, UserContext user)
    {
        var ticket = await GetAsync(id);
        if (!_policy.CanEditTicket(user, ticket)) throw new UnauthorizedAccessException("Not allowed.");

        var oldValue = $"AssignedTo={ticket.AssignedTo};Status={ticket.Status}";
        ticket.AssignTo(dto.AssigneeId);

        await _tickets.UpdateAsync(ticket);
        var newValue = $"AssignedTo={ticket.AssignedTo};Status={ticket.Status}";
        await _audit.InsertAsync(id, user.UserId, "TicketAssigned", oldValue, newValue);
    }

    public async Task CloseAsync(int id, TicketCloseDto dto, UserContext user)
    {
        var ticket = await GetAsync(id);
        if (!_policy.CanEditTicket(user, ticket)) throw new UnauthorizedAccessException("Not allowed.");

        var oldValue = $"Status={ticket.Status}";
        ticket.Close(dto.Reason);

        await _tickets.UpdateAsync(ticket);
        var newValue = $"Status={ticket.Status}";
        await _audit.InsertAsync(id, user.UserId, "TicketClosed", oldValue, newValue);
    }
}
