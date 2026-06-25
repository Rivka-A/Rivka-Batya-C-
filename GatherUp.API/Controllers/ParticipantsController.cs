using GatherUp.BL.Services;
using GatherUp.Core.DO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GatherUp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ParticipantsController : ControllerBase
{
    private readonly ParticipantService _participantService;

    public ParticipantsController(ParticipantService participantService)
    {
        _participantService = participantService;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public IActionResult Register([FromBody] Participant participant)
    {
        if (string.IsNullOrWhiteSpace(participant.Name) || string.IsNullOrWhiteSpace(participant.Email))
            return BadRequest(new { error = "שם ואימייל הם שדות חובה." });

        _participantService.RegisterParticipant(participant);
        return NoContent();
    }

    [HttpPost("join-event/{eventId}")]
    public IActionResult JoinEvent(int eventId)
    {
        var callerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        _participantService.JoinEvent(callerId, eventId);
        return NoContent();
    }

    [HttpGet("by-event/{eventId}")]
    public IActionResult GetByEvent(int eventId) =>
        Ok(_participantService.GetEventParticipants(eventId));

    [Authorize(Roles = "Manager")]
    [HttpPost("add-to-event/{eventId}")]
    public IActionResult AddToEvent(int eventId, [FromBody] Participant participant,
        [FromServices] EventService eventService)
    {
        var ev = eventService.GetEvent(eventId);
        if (ev is null) return NotFound(new { error = "האירוע לא נמצא." });

        var callerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (ev.ManagerId != callerId)
            return Forbid();

        _participantService.AddParticipantToEvent(participant, eventId);
        return NoContent();
    }

    private IActionResult AddToEventInternal(int eventId, Participant participant, int callerId)
    {
        _participantService.AddParticipantToEvent(participant, eventId);
        return NoContent();
    }

    [HttpPut("{participantId}/confirm/{eventId}")]
    public IActionResult ConfirmAttendance(int participantId, int eventId, [FromBody] bool isAttending)
    {
        var callerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (callerId != participantId)
            return Forbid();

        _participantService.JoinEvent(participantId, eventId);
        _participantService.ConfirmAttendance(participantId, isAttending);
        return NoContent();
    }

    [HttpPut("{participantId}/preferences")]
    public IActionResult UpdatePreferences(int participantId, [FromBody] List<NotificationPreference> preferences)
    {
        var callerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (callerId != participantId)
            return Forbid();

        _participantService.UpdateNotificationPreferences(participantId, preferences);
        return NoContent();
    }

    [Authorize(Roles = "Manager")]
    [HttpPost("by-event/{eventId}/send-invitations")]
    public async Task<IActionResult> SendInvitations(int eventId, [FromBody] string invitationLink,
        [FromServices] EventService eventService)
    {
        var ev = eventService.GetEvent(eventId);
        if (ev is null) return NotFound(new { error = "האירוע לא נמצא." });

        var callerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (ev.ManagerId != callerId) return Forbid();

        await _participantService.SendInvitationsToUnansweredAsync(eventId, invitationLink);
        return NoContent();
    }

    [Authorize(Roles = "Manager")]
    [HttpPost("by-event/{eventId}/notify-by-preference")]
    public async Task<IActionResult> NotifyByPreference(int eventId, [FromBody] NotifyByPreferenceRequest request,
        [FromServices] EventService eventService)
    {
        if (request is null)
            return BadRequest(new { error = "גוף הבקשה חסר." });

        var ev = eventService.GetEvent(eventId);
        if (ev is null) return NotFound(new { error = "האירוע לא נמצא." });

        var callerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (ev.ManagerId != callerId) return Forbid();

        await _participantService.NotifyParticipantsByPreferenceAsync(eventId, request.Preference, request.Subject, request.Message);
        return NoContent();
    }
}

public record NotifyByPreferenceRequest(NotificationPreference Preference, string Subject, string Message);
