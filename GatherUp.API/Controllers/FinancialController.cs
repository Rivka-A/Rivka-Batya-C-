using GatherUp.BL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GatherUp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Manager")]
public class FinancialController : ControllerBase
{
    private readonly FinanceService _financeService;
    private readonly EventService _eventService;

    public FinancialController(FinanceService financeService, EventService eventService)
    {
        _financeService = financeService;
        _eventService = eventService;
    }

    [HttpGet("summary/{eventId}")]
    public IActionResult GetSummary(int eventId)
    {
        var ev = _eventService.GetEvent(eventId);
        if (ev is null) return NotFound();

        var callerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (ev.ManagerId != callerId) return Forbid();

        return Ok(_financeService.GetFinanceSummary(eventId));
    }

    [HttpGet("receipts/{eventId}")]
    public IActionResult GetReceipts(int eventId)
    {
        var ev = _eventService.GetEvent(eventId);
        if (ev is null) return NotFound();

        var callerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (ev.ManagerId != callerId) return Forbid();

        return Ok(_financeService.GetAllReceiptsSorted(eventId));
    }

    [HttpPost("payment/{participantId}")]
    public IActionResult RegisterPayment(int participantId, [FromBody] decimal amount)
    {
        // בדיקה שהמשתתף שייך לאחד מאירועי המנהל המחובר
        var callerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var participantBelongsToManager = _eventService.GetEventsAsManager(callerId)
            .Any(ev => ev.ParticipantIds.Contains(participantId));
        if (!participantBelongsToManager)
            return Forbid();

        _financeService.RegisterPayment(participantId, amount);
        return NoContent();
    }

    [HttpPost("vendor-debt/{vendorId}")]
    public IActionResult AddVendorDebt(int vendorId, [FromBody] decimal amount)
    {
        // בדיקה שהספק שייך לאחד מאירועי המנהל המחובר
        var callerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var vendorBelongsToManager = _eventService.GetEventsAsManager(callerId)
            .Any(ev => ev.VendorIds.Contains(vendorId));
        if (!vendorBelongsToManager)
            return Forbid();

        _financeService.AddVendorDebt(vendorId, amount);
        return NoContent();
    }

    [HttpPost("reminders/{eventId}")]
    public async Task<IActionResult> SendReminders(int eventId, [FromBody] string bankDetails)
    {
        var ev = _eventService.GetEvent(eventId);
        if (ev is null) return NotFound();

        var callerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (ev.ManagerId != callerId) return Forbid();

        await _financeService.SendPaymentRemindersAsync(eventId, bankDetails);
        return NoContent();
    }
}
