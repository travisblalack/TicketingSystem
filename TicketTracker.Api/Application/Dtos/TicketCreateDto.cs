namespace TicketTracker.Api.Application.Dtos;

public sealed record TicketCreateDto(string Title, string Description, string Priority);
