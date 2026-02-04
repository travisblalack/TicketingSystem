using Microsoft.AspNetCore.Mvc;
using TicketTracker.Api.Application;
using TicketTracker.Api.Application.Dtos;
using TicketTracker.Api.Application.Interfaces;
using TicketTracker.Api.Domain;

namespace TicketTracker.Api.Controllers;

[ApiController]
[Route("api/tickets/{ticketId:int}/[controller]")]
public sealed class CommentsController : ControllerBase
{
    private readonly ICommentRepository _comments;

    public CommentsController(ICommentRepository comments) => _comments = comments;

    // TEMP: fake user context (replace with JWT later)
    private UserContext CurrentUser => new(UserId: 2, Role: "Staff");

    [HttpGet]
    public async Task<IActionResult> List(int ticketId)
        => Ok(await _comments.ListByTicketAsync(ticketId));

    [HttpPost]
    public async Task<IActionResult> Create(int ticketId, [FromBody] CommentCreateDto dto)
    {
        var now = DateTime.UtcNow;

        var comment = new Comment(
            id: 0,
            ticketId: ticketId,
            authorId: CurrentUser.UserId,
            body: dto.Body,
            isDeleted: false,
            createdAt: now,
            updatedAt: now
        );

        var id = await _comments.CreateAsync(comment);
        return Created($"/api/tickets/{ticketId}/comments/{id}", new { id });
    }
}
