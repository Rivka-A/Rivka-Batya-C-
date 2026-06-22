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

    [HttpGet("by-event/{eventId}")]
    public IActionResult GetByEvent(int eventId) =>
        Ok(_participantService.GetEventParticipants(eventId));

    [Authorize(Roles = "Manager")]
    [HttpPost("add-to-event/{eventId}")]
    public IActionResult AddToEvent(int eventId, [FromBody] Participant participant)
    {
        _participantService.AddParticipantToEvent(participant, eventId);
        return NoContent();
    }

    [HttpPut("{participantId}/confirm")]
    public IActionResult ConfirmAttendance(int participantId, [FromBody] bool isAttending)
    {
        var callerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (callerId != participantId)
            return Forbid();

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
    public async Task<IActionResult> SendInvitations(int eventId, [FromBody] string invitationLink)
    {
        await _participantService.SendInvitationsToUnansweredAsync(eventId, invitationLink);
        return NoContent();
    }

    [Authorize(Roles = "Manager")]
    [HttpPost("by-event/{eventId}/notify-by-preference")]
    public async Task<IActionResult> NotifyByPreference(int eventId, [FromBody] NotifyByPreferenceRequest request)
    {
        await _participantService.NotifyParticipantsByPreferenceAsync(eventId, request.Preference, request.Subject, request.Message);
        return NoContent();
    }
}

public record NotifyByPreferenceRequest(NotificationPreference Preference, string Subject, string Message);
