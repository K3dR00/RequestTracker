using Microsoft.AspNetCore.Mvc;
using RequestTracker.Models;
using RequestTracker.Services;

namespace RequestTracker.Api.Controllers;

[ApiController]
[Route("api/requests")]
public class RequestsController : ControllerBase
{
    private readonly IRequestService _service;

    public RequestsController(IRequestService service)
        => _service = service;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserRequest>>> GetAll(
        [FromQuery] RequestStatus? status)
        => Ok(await _service.GetAllAsync(status));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserRequest>> GetById(Guid id)
    {
        var request = await _service.GetByIdAsync(id);
        return request is null ? NotFound() : Ok(request);
    }

    [HttpPost]
    public async Task<ActionResult<UserRequest>> Create([FromBody] RequestCreateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            return BadRequest("Тема заявки обязательна");

        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UserRequest>> Update(Guid id, [FromBody] RequestUpdateDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpPut("{id:guid}/status")]
    public async Task<ActionResult<UserRequest>> ChangeStatus(Guid id, [FromBody] ChangeStatusDto dto)
    {
        var updated = await _service.ChangeStatusAsync(id, dto.Status);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
        => await _service.DeleteAsync(id) ? NoContent() : NotFound();
}
