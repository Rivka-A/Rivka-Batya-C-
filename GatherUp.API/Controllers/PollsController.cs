using GatherUp.BL.Services;
using GatherUp.Core.DO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GatherUp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PollsController : ControllerBase
{
    private readonly PollService _pollService;
    private readonly EventService _eventService;

    public PollsController(PollService pollService, EventService eventService)
    {
        _pollService = pollService;
        _eventService = eventService;
    }

    [HttpPost("create/{eventId}")]
    public IActionResult CreatePoll(int eventId, [FromBody] CreatePollRequest request)
    {
        var ev = _eventService.GetEvent(eventId);
        if (ev is null) return NotFound();

        var callerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (ev.ManagerId != callerId) return Forbid();

        _pollService.CreatePoll(eventId, request.Title, request.Description, request.Questions);
        return NoContent();
    }

    [HttpPost("{pollId}/vote")]
    public IActionResult SubmitVote(int pollId, [FromBody] VoteRequest request)
    {
        var callerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (callerId != request.ParticipantId) return Forbid();

        _pollService.SubmitVote(pollId, request.QuestionId, request.ParticipantId, request.Answer);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpGet("{pollId}/results")]
    public IActionResult GetResults(int pollId) =>
        Ok(_pollService.GetPollResults(pollId));

    [HttpGet("{pollId}/exists-in-event/{eventId}")]
    public IActionResult PollExistsInEvent(int pollId, int eventId) =>
        Ok(_pollService.PollExistsInEvent(eventId, pollId));
}

public record CreatePollRequest(string Title, string? Description, List<PollQuestion> Questions);
public record VoteRequest(int QuestionId, int ParticipantId, string Answer);
