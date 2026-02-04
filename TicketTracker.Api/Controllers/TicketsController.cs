using Microsoft.AspNetCore.Mvc;
using TicketTracker.Api.Application;
using TicketTracker.Api.Application.Dtos;
using TicketTracker.Api.Application.Services;

namespace TicketTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TicketsController : ControllerBase
{
    private readonly TicketService _service;

    public TicketsController(TicketService service) => _service = service;

    // TEMP: fake user context (replace with JWT later)
    private UserContext CurrentUser => new(UserId: 2, Role: "Staff");

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? q,
        [FromQuery] string? status,
        [FromQuery] string? priority,
        [FromQuery] int? assignedTo,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var tickets = await _service.SearchAsync(q, status, priority, assignedTo, page, pageSize);
        return Ok(tickets);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
        => Ok(await _service.GetAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TicketCreateDto dto)
    {
        var id = await _service.CreateAsync(dto, CurrentUser);
        return CreatedAtAction(nameof(Get), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] TicketUpdateDto dto)
    {
        await _service.UpdateAsync(id, dto, CurrentUser);
        return NoContent();
    }

    [HttpPost("{id:int}/assign")]
    public async Task<IActionResult> Assign(int id, [FromBody] TicketAssignDto dto)
    {
        await _service.AssignAsync(id, dto, CurrentUser);
        return NoContent();
    }

    [HttpPost("{id:int}/close")]
    public async Task<IActionResult> Close(int id, [FromBody] TicketCloseDto dto)
    {
        await _service.CloseAsync(id, dto, CurrentUser);
        return NoContent();
    }
}
