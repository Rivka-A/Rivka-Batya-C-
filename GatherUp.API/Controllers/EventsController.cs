using GatherUp.BL.Services;
using GatherUp.Core.DO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GatherUp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EventsController : ControllerBase
{
    private readonly EventService _eventService;

    public EventsController(EventService eventService)
    {
        _eventService = eventService;
    }

    [AllowAnonymous]
    [HttpGet("{id}")]
    public IActionResult GetEvent(int id)
    {
        var ev = _eventService.GetEvent(id);
        return ev is null ? NotFound(new { error = "האירוע לא נמצא." }) : Ok(ev);
    }

    [HttpGet]
    public IActionResult GetMyEvents()
    {
        var callerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = User.FindFirstValue(ClaimTypes.Role);

        var events = role switch
        {
            "Manager" => _eventService.GetEventsAsManager(callerId),
            "Host" => _eventService.GetEventsAsHost(callerId),
            _ => _eventService.GetEventsAsParticipant(callerId)
        };

        return Ok(events);
    }

    [HttpGet("by-manager/{managerId}")]
    public IActionResult GetByManager(int managerId) =>
        Ok(_eventService.GetEventsAsManager(managerId));

    [HttpGet("by-host/{hostId}")]
    public IActionResult GetByHost(int hostId) =>
        Ok(_eventService.GetEventsAsHost(hostId));

    [HttpGet("by-participant/{participantId}")]
    public IActionResult GetByParticipant(int participantId) =>
        Ok(_eventService.GetEventsAsParticipant(participantId));

    [Authorize(Roles = "Manager")]
    [HttpPost]
    public IActionResult CreateEvent([FromBody] Event newEvent)
    {
        if (newEvent is null)
            return BadRequest(new { error = "גוף הבקשה חסר." });

        // אכוף שהמנהל המחובר הוא בעל האירוע — לא ניתן לזייף managerId
        var callerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        newEvent.ManagerId = callerId;

        _eventService.CreateEvent(newEvent);
        return CreatedAtAction(nameof(GetEvent), new { id = newEvent.Id }, newEvent);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateEvent(int id, [FromBody] UpdateEventRequest request)
    {
        var ev = _eventService.GetEvent(id);
        if (ev is null) return NotFound(new { error = "האירוע לא נמצא." });

        var callerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (ev.ManagerId != callerId)
            return Forbid();

        _eventService.UpdateEvent(request.UpdatedEvent, request.ChangeDescription);
        return NoContent();
    }

    [HttpPost("{id}/notify-all")]
    public async Task<IActionResult> NotifyAll(int id, [FromBody] NotifyRequest request)
    {
        var ev = _eventService.GetEvent(id);
        if (ev is null) return NotFound(new { error = "האירוע לא נמצא." });

        var callerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (ev.ManagerId != callerId)
            return Forbid();

        await _eventService.NotifyAllParticipantsAsync(id, request.Subject, request.Message);
        return NoContent();
    }

    [HttpPost("{id}/invite-host")]
    public async Task<IActionResult> InviteHost(int id, [FromBody] string invitationContent)
    {
        var ev = _eventService.GetEvent(id);
        if (ev is null) return NotFound(new { error = "האירוע לא נמצא." });

        var callerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (ev.ManagerId != callerId)
            return Forbid();

        await _eventService.SendHostInvitationAsync(id, invitationContent);
        return NoContent();
    }
}

public record UpdateEventRequest(Event UpdatedEvent, string ChangeDescription);
public record NotifyRequest(string Subject, string Message);
